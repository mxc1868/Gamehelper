namespace ShowMeWisp
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Linq;
    using System.Numerics;
    using System.Threading.Tasks;
    using Coroutine;
    using GameHelper;
    using GameHelper.CoroutineEvents;
    using GameHelper.Plugin;
    using GameHelper.RemoteEnums;
    using GameHelper.RemoteObjects.Components;
    using GameHelper.RemoteObjects.States.InGameStateObjects;
    using ImGuiNET;
    using Newtonsoft.Json;

    public sealed partial class ShowMeWispCore : PCore<ShowMeWispSettings>
    {
        private ActiveCoroutine? areaChanged;
        private ActiveCoroutine? gameClosed;
        private ActiveCoroutine? debugTick;
        private WispObservation[] observations = [];
        private List<WildwoodEvent> terrainEvents = [];
        private Dictionary<string, List<Vector2>>? terrainSource;
        private AltarSnapshot altars = new();
        private sealed record AltarResult(WispObservation[] Items, string? Error = null, long DurationMs = 0);
        private sealed record AwakeResult(WispScanReport Report, WispObservation[] Items, bool Signal,
            WispApiSnapshot[]? Public, WispApiSnapshot? Fresh, bool Manual, string? Error);
        private Task<AwakeResult>? awakeScan;
        private long lastPublish;
        private long lastFrame;
        private long maxFrameGap;
        private Task<AltarResult>? altarScan;
        private AltarSurvey survey = new();
        private int altarGeneration;
        private long nextAltarScan;
        private bool wildwood;
        private IntPtr areaAddress;
        private string areaHash = string.Empty;
        private long nextScan;
        private long nextRenderSample;
        private long nextDrawException;
        private int generation;
        private int visited;
        private double scanMilliseconds;
        private DateTime? lastScanUtc;
        private string status = string.Empty;
        private string SettingsPath => Path.Join(this.DllDirectory, "config", "settings.txt");

        public override void OnEnable(bool isGameOpened)
        {
            this.OnDisable();
            try
            {
                var settingsToRead = WispSettingsFile.FindForRead(this.DllDirectory);
                if (File.Exists(settingsToRead))
                    this.Settings = JsonConvert.DeserializeObject<ShowMeWispSettings>(File.ReadAllText(settingsToRead)) ?? new();
            }
            catch (Exception ex)
            {
                this.Settings = new();
                this.status = ex.Message;
            }
            this.Settings.Normalize();
            this.areaChanged = CoroutineHandler.Start(this.ResetOn(RemoteEvents.AreaChanged));
            this.gameClosed = CoroutineHandler.Start(this.ResetOn(GameHelperEvents.OnClose));
            this.debugTick = CoroutineHandler.Start(this.DebugHeartbeat());
        }

        public override void OnDisable()
        {
            this.areaChanged?.Cancel();
            this.gameClosed?.Cancel();
            this.debugTick?.Cancel();
            this.areaChanged = null;
            this.gameClosed = null;
            this.debugTick = null;
            this.probeRequested = false;
            this.scanRequested = false;
            this.apiComparisonRequested = false;
            this.StopCapture("plugin_disabled");
            this.Reset();
        }

        private void Reset()
        {
            this.Remember("reset", new { PreviousAreaHash = this.areaHash, PreviousGeneration = this.generation });
            this.generation++;
            this.altars = new();
            this.survey = new();
            this.wildwood = false;
            this.nextAltarScan = 0;
            this.observations = [];
            this.terrainEvents.Clear();
            this.terrainSource = null;
            this.areaAddress = IntPtr.Zero;
            this.areaHash = string.Empty;
            this.nextScan = 0;
            this.lastPublish = this.lastFrame = this.maxFrameGap = 0;
            // Keep the last completed reports for post-transition diagnosis.
        }

        private IEnumerator<Wait> ResetOn(Event eventToWatch)
        {
            while (true)
            {
                yield return new Wait(eventToWatch);
                this.Reset();
            }
        }

        public override void SaveSettings()
        {
            try
            {
                this.Settings.Normalize();
                Directory.CreateDirectory(Path.GetDirectoryName(this.SettingsPath)!);
                File.WriteAllText(this.SettingsPath, JsonConvert.SerializeObject(this.Settings, Formatting.Indented));
            }
            catch (Exception ex) { this.status = ex.Message; }
        }

        public override void DrawUI()
        {
            this.drawCalls++;
            try { this.DrawFrame(); }
            catch (Exception ex)
            {
                this.SetGate("draw_exception");
                this.renderReport.Values["Exception"] = ex.ToString();
                this.status = ex.Message;
                if (Environment.TickCount64 >= this.nextDrawException)
                {
                    this.Remember("draw_exception", new { AreaHash = this.areaHash, Error = ex.ToString() });
                    this.nextDrawException = Environment.TickCount64 + 2000;
                }
            }
        }

        private void DrawFrame()
        {
            var state = Core.States.GameCurrentState;
            if (state is not (GameStateTypes.InGameState or GameStateTypes.EscapeState))
            {
                if (this.areaAddress != IntPtr.Zero) this.Reset();
                this.SetGate("game_state:" + state);
                return;
            }

            var area = Core.States.InGameStateObject.CurrentAreaInstance;
            var details = Core.States.InGameStateObject.CurrentWorldInstance.AreaDetails;
            if (area.Address == IntPtr.Zero || !area.Player.IsValid || details.IsTown || details.IsHideout)
            {
                if (this.areaAddress != IntPtr.Zero) this.Reset();
                this.SetGate(area.Address == IntPtr.Zero ? "area_missing" : !area.Player.IsValid ? "player_invalid" : "town_or_hideout");
                return;
            }
            if (area.Address != this.areaAddress || area.AreaHash != this.areaHash)
            {
                this.Reset();
                this.areaAddress = area.Address;
                this.areaHash = area.AreaHash;
                this.wildwood = area.TgtTilesLocations.Keys.Any(k =>
                    k.Contains("/Woods/AzmeriLeague/", StringComparison.OrdinalIgnoreCase));
            }

            if (area.TgtTilesLocations.Count != 0 && !ReferenceEquals(this.terrainSource, area.TgtTilesLocations))
            {
                this.terrainSource = area.TgtTilesLocations;
                this.terrainEvents = WildwoodTerrain.Find(this.terrainSource,
                    GameOffsets.Objects.States.InGameState.TileStructure.TileToGridConversion);
                this.wildwood |= this.terrainEvents.Count > 0;
            }

            // Explicit diagnostics continue while inspecting settings; normal rendering keeps its gates.
            if (this.probeRequested)
            {
                this.probeRequested = false;
                this.RunSourceProbe(area);
            }
            var hidden = state != GameStateTypes.InGameState || (this.Settings.HideWhenUnfocused && !Core.Process.Foreground);
            var now = Environment.TickCount64;
            if (!hidden && this.lastFrame != 0) this.maxFrameGap = Math.Max(this.maxFrameGap, now - this.lastFrame);
            this.lastFrame = hidden ? 0 : now;
            if (this.awakeScan is { IsCompleted: true } finished)
            {
                this.awakeScan = null;
                var result = finished.GetAwaiter().GetResult();
                if (result.Report.Generation == this.generation && result.Report.AreaHash == area.AreaHash &&
                    area.Address == this.areaAddress) this.Publish(area, result);
            }
            if (this.awakeScan == null && (this.capture?.Active == true || this.scanRequested || !hidden) &&
                now >= this.nextScan)
            {
                this.scanRequested = false;
                this.StartScan(area);
            }
            if (hidden) { this.SetGate(state != GameStateTypes.InGameState ? "escape_menu" : "game_unfocused"); return; }
            if (this.Settings.HideWhenPanelsOpen && Core.States.InGameStateObject.GameUi.IsAnyLargePanelOpen)
            { this.SetGate("large_panel_open"); return; }
            WispRenderReport? sampled = null;
            if (Environment.TickCount64 >= this.nextRenderSample)
            {
                sampled = new();
                this.nextRenderSample = Environment.TickCount64 + 500;
            }
            WispRenderer.Draw(this.observations, this.terrainEvents, this.Settings, (key, fallback) => this.PluginText.T(key, fallback), sampled);
            if (sampled != null) this.renderReport = sampled;
        }

        private void StartScan(AreaInstance area)
        {
            var address = this.areaAddress;
            var report = new WispScanReport { AreaHash = this.areaHash, Generation = this.generation };
            var manual = this.apiComparisonRequested;
            this.apiComparisonRequested = false;
            WispApiSnapshot[]? snapshots = null;
            WispApiSnapshot? freshSnapshot = null;
            if (manual || (this.capture?.Active == true && Environment.TickCount64 >= this.nextApiComparison))
            {
                // Only explicit diagnostics touch the host's live component caches.
                snapshots = [this.ReadPublicApi(area, false), this.ReadPublicApi(area, true)];
                freshSnapshot = this.NewApiSnapshot("fresh_entity_scan", area, report.Stages);
            }
            this.nextScan = Environment.TickCount64 + this.Settings.ScanIntervalMs;
            this.awakeScan = Task.Run(() => ReadAwake(area, address, report, snapshots, freshSnapshot, manual));
        }

        private static AwakeResult ReadAwake(AreaInstance area, IntPtr address, WispScanReport report,
            WispApiSnapshot[]? snapshots, WispApiSnapshot? freshSnapshot, bool manual)
        {
            var started = Stopwatch.GetTimestamp();
            try
            {
                if (area.Address != address || area.AreaHash != report.AreaHash)
                    return new(report, [], false, snapshots, freshSnapshot, manual, "Area changed");
                var samples = new ConcurrentDictionary<uint, WispObservation>();
                var signal = 0;
                area.ScanEntities(EntityScanSource.Awake, WispClassifier.IsCandidate, (_, entity) =>
                {
                    if (WispClassifier.IsWildwoodSignal(entity.Path))
                        System.Threading.Interlocked.Exchange(ref signal, 1);
                    WispApiEntity? evidence = null;
                    if (freshSnapshot?.Reserve() == true)
                    {
                        evidence = ApiEntity(entity);
                        freshSnapshot.Entities[evidence.Identity] = evidence;
                    }
                    try
                    {
                        var sample = ReadObservation(entity, report.Stages, evidence);
                        if (sample != null) samples[sample.Id] = sample;
                    }
                    catch (Exception ex)
                    {
                        if (evidence != null)
                        {
                            evidence.ReadStatus = "fresh_read_exception";
                            evidence.Error = ex.ToString()[..Math.Min(ex.ToString().Length, 2048)];
                        }
                        throw;
                    }
                }, report.Stages);
                return new(report, samples.Values.ToArray(), signal != 0, snapshots, freshSnapshot, manual, null);
            }
            catch (Exception ex)
            {
                report.Discarded = true;
                report.Stages.Record("scan_exception", detail: ex.ToString());
                return new(report, [], false, snapshots, freshSnapshot, manual, ex.Message);
            }
            finally
            {
                report.Milliseconds = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
                report.CompletedUtc = DateTime.UtcNow;
            }
        }

        private void Publish(AreaInstance area, AwakeResult result)
        {
            var report = result.Report;
            this.visited = (int)report.Stages.Counts.GetValueOrDefault("entry_seen");
            this.scanMilliseconds = report.Milliseconds;
            // Keep a small idle window on slow maps without multiplying a single stall into seconds.
            if (!this.scanRequested)
                this.nextScan = Math.Max(this.nextScan, Environment.TickCount64 + (long)Math.Min(150, report.Milliseconds / 2));
            this.lastReport = report;
            this.lastScanUtc = report.CompletedUtc;
            this.status = result.Error ?? string.Empty;
            if (result.Error == null)
            {
                this.wildwood |= result.Signal || Core.States.InGameStateObject.CurrentWorldInstance.AreaDetails.Id == "MapUniqueWildwood";
                var sleeping = this.RefreshAltars(area, report.Stages);
                var now = Environment.TickCount64;
                var updated = this.altars.Merge(result.Items, now);
                this.terrainEvents.RemoveAll(e => e.Key == "event.omen" && updated.Any(e.ConfirmedBy));
                if (this.wildwood && this.Settings.LogAltarTerrain)
                    this.LogAltars(area, result.Items, sleeping, new SurveyTiming(report.Milliseconds,
                        this.lastPublish == 0 ? 0 : now - this.lastPublish, this.maxFrameGap, sleeping?.DurationMs));
                this.lastPublish = now;
                this.maxFrameGap = 0;
                this.RecordChanges(updated);
                this.observations = updated;
                report.Observations = updated.Length;
            }
            else this.observations = [];
            this.capture?.Write("scan", report);
            if (result.Public != null && result.Fresh != null)
            {
                this.CompleteApiComparison(area, result.Public, result.Fresh, report);
                if (result.Manual) this.ExportSamples();
            }
        }

        private void LogAltars(AreaInstance area, WispObservation[] awake, AltarResult? sleeping, SurveyTiming timing)
        {
            try
            {
                Vector2? position = null;
                if (area.Player.TryGetComponent<Render>(out var player) && player.IsParentValid(area.Player.Address))
                {
                    var grid = new Vector2(player.GridPosition.X, player.GridPosition.Y);
                    if (WispRenderer.IsFinite(grid)) position = grid;
                }
                this.survey.Enqueue(Path.Join(this.DiagnosticsDirectory, "altars"),
                    Core.States.InGameStateObject.CurrentWorldInstance.AreaDetails.Id, this.areaHash,
                    GameOffsets.Objects.States.InGameState.TileStructure.TileToGridConversion,
                    area.TgtTilesLocations, position, awake, sleeping?.Items, sleeping?.Error, timing);
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }

        private AltarResult? RefreshAltars(AreaInstance area, EntityScanDiagnostics stages)
        {
            var now = Environment.TickCount64;
            AltarResult? result = null;
            if (!this.Settings.FindDistantAltars || !this.wildwood)
            {
                this.altars.Replace([], now);
                this.altarGeneration = -1;
                return null;
            }

            if (this.altarScan is { IsCompleted: true } finished)
            {
                this.altarScan = null;
                if (this.altarGeneration == this.generation)
                {
                    result = finished.GetAwaiter().GetResult();
                    this.nextAltarScan = now + AltarSnapshot.Cooldown(result.DurationMs);
                    this.altars.Replace(result.DurationMs <= 5000 ? result.Items : [], now);
                    stages.Record("sleeping_altars", detail: result.Error ?? result.Items.Length.ToString());
                }
            }
            if (this.altarScan != null || now < this.nextAltarScan) return result;
            this.altarGeneration = this.generation;
            var address = this.areaAddress;
            var hash = this.areaHash;
            // Read metadata before constructing entities. Radar's full scan constructs
            // every sleeping entity, including unrelated decorations.
            this.altarScan = Task.Run<AltarResult>(() =>
            {
                var started = Environment.TickCount64;
                try
                {
                    if (area.Address != address || area.AreaHash != hash) return new AltarResult([], "Area changed");
                    var results = new ConcurrentBag<WispObservation>();
                    var diagnostics = new EntityScanDiagnostics(0);
                    area.ScanEntities(EntityScanSource.Sleeping, WispClassifier.IsAltarPath, (_, entity) =>
                    {
                        if (ReadObservation(entity, diagnostics) is { } item) results.Add(item);
                    });
                    return area.Address == address && area.AreaHash == hash
                        ? new AltarResult(results.ToArray(), null, Environment.TickCount64 - started) : new AltarResult([], "Area changed");
                }
                catch (Exception ex)
                {
                    return new AltarResult([], ex.GetType().Name, Environment.TickCount64 - started);
                }
            });
            return result;
        }

        private static WispObservation? ReadObservation(Entity entity, EntityScanDiagnostics diagnostics,
            WispApiEntity? evidence = null, bool recreateComponents = false)
        {
            void Record(string stage, string detail = "")
            {
                diagnostics.Record(stage, entity.Id, entity.Address.ToInt64(), entity.Path, detail);
                if (evidence != null) evidence.ReadStatus = stage;
            }
            bool ReadComponent<T>(Func<IntPtr, T> constructor, [NotNullWhen(true)] out T? component) where T : ComponentBase
            {
                // false avoids populating the public entity's cache, but DOES NOT bypass existing cache entries.
                if (!entity.TryGetComponent(out component, shouldCache: evidence == null)) return false;
                if (recreateComponents) component = constructor(component.Address);
                if (evidence != null)
                    evidence.Components[typeof(T).Name] = new(component.Address.ToInt64(), component.IsParentValid(entity.Address));
                return true;
            }
            var animatedPath = string.Empty;
            var modelPath = string.Empty;
            if (!ReadComponent<Animated>(static address => new Animated(address), out var animated)) Record("animated_missing");
            else if (!animated.IsParentValid(entity.Address)) Record("animated_parent_invalid", $"Address=0x{animated.Address.ToInt64():X}");
            else
            {
                animatedPath = animated.Path;
                modelPath = animated.ModelPath;
                Record(string.IsNullOrEmpty(animatedPath) ? "animated_path_empty" : "animated_path_read",
                    $"Address=0x{animated.Address.ToInt64():X}; AnimatedPath={animatedPath}; ModelPath={modelPath}");
            }
            var classification = WispClassifier.Classify(entity.Path, animatedPath, modelPath);
            if (evidence != null)
            {
                evidence.AnimatedPath = animatedPath;
                evidence.ModelPath = modelPath;
                evidence.Kind = classification?.Kind;
                evidence.Size = classification?.Size;
            }
            if (classification == null) Record("classification_unmatched");
            else Record(classification.Value.Kind == WispKind.UnknownResource ? "classification_unknown" : "classification_known", classification.Value.Kind.ToString());
            if (classification is { } resourceClass && WispClassifier.IsResource(resourceClass.Kind))
                Record(resourceClass.Size == WispSize.Unknown ? "wisp_size_unknown" : "wisp_size_known", resourceClass.Size.ToString());
            if (!ReadComponent<Render>(static address => new Render(address), out var render)) { Record("render_missing"); return null; }
            if (!render.IsParentValid(entity.Address)) { Record("render_parent_invalid", $"Address=0x{render.Address.ToInt64():X}"); return null; }
            var pos = render.WorldPosition;
            var world = new Vector3(pos.X, pos.Y, pos.Z);
            var grid = new Vector2(render.GridPosition.X, render.GridPosition.Y);
            var bounds = render.ModelBounds;
            if (evidence != null)
            {
                evidence.World = world; evidence.Grid = grid; evidence.TerrainHeight = render.TerrainHeight;
                evidence.Bounds = new Vector3(bounds.X, bounds.Y, bounds.Z);
            }
            Record("render_values", $"Address=0x{render.Address.ToInt64():X}; World={world}; Grid={grid}; Terrain={render.TerrainHeight}; Bounds={bounds}");
            if (!WispRenderer.IsFinite(world) || !WispRenderer.IsFinite(grid) || !float.IsFinite(render.TerrainHeight))
            { Record("position_nonfinite"); return null; }

            var consumed = false;
            var stateKnown = true;
            if (classification?.Kind == WispKind.Chest)
            {
                stateKnown = ReadComponent<Chest>(static address => new Chest(address), out var chest) && chest.IsParentValid(entity.Address);
                consumed = stateKnown && chest!.IsOpened;
                if (evidence != null) evidence.ChestOpened = stateKnown ? consumed : null;
                Record(stateKnown ? "chest_state_read" : "chest_state_unavailable", $"IsOpened={consumed}");
            }
            else if (classification == null || WispClassifier.UsesActivation(classification.Value.Kind))
            {
                stateKnown = false;
                if (ReadComponent<StateMachine>(static address => new StateMachine(address), out var machine) && machine.IsParentValid(entity.Address))
                {
                    Record("state_machine_values", $"Address=0x{machine.Address.ToInt64():X}; " + string.Join("; ", machine.States.Take(32).Select(x => $"{x.Name}={x.Value}")));
                    var activated = machine.States.FirstOrDefault(x => x.Name == "activated");
                    if (evidence != null)
                    {
                        evidence.States = machine.States.Take(32).Select(x => $"{(x.Name.Length > 128 ? x.Name[..128] : x.Name)}={x.Value}").OrderBy(x => x, StringComparer.Ordinal).ToArray();
                        evidence.ActivatedValue = activated?.Value;
                    }
                    stateKnown = activated != null;
                    consumed = activated?.Value == 1;
                }
                if (!stateKnown) Record("activation_state_unavailable");
            }
            if (classification == null) { Record("classification_unmatched"); return null; }
            Record(consumed ? "observation_consumed" : "observation_ready", $"Kind={classification.Value.Kind}; StateKnown={stateKnown}");
            var observation = new WispObservation(entity.Id, entity.Address.ToInt64(), entity.Path, animatedPath, modelPath,
                classification.Value, grid, world, render.TerrainHeight,
                new Vector3(bounds.X, bounds.Y, bounds.Z), consumed, stateKnown);
            if (evidence != null) evidence.Observation = observation;
            return observation;
        }
    }
}
