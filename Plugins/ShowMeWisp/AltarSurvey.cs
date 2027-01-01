namespace ShowMeWisp
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Numerics;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    internal sealed record SurveyTiming(double AwakeMs, long UpdateGapMs, long MaxFrameGapMs, long? SleepingMs);

    // One local, append-only recording per Wildwood visit. Store Radar's grid origins
    // once so missing altar matches can be compared against the route actually visited.
    internal sealed class AltarSurvey
    {
        private readonly HashSet<(string, uint, string, bool, bool)> seen = new();
        private readonly HashSet<(int, int)> visited = new();
        private string? file;
        private bool layoutWritten;
        private bool blood;
        private long bytes;
        private volatile string? error;
        internal string? Error => this.error;
        private int pending;
        private bool layoutQueued;
        private DateTime sampleUtc;
        internal Task PendingWrites { get; private set; } = Task.CompletedTask;

        // The render thread is the sole producer. Chain writes in sample order and
        // bound retained snapshots if the disk is slow. Never retain the live area.
        internal void Enqueue(string directory, string areaId, string areaHash, int tileSize,
            Dictionary<string, List<Vector2>> tiles, Vector2? player, WispObservation[] awake,
            WispObservation[]? sleeping, string? scanError, SurveyTiming timing)
        {
            if (this.Error != null || Volatile.Read(ref this.pending) >= 16) return;
            var utc = DateTime.UtcNow;
            // Core clears the dictionary on area changes but never mutates published tile lists.
            var layout = !this.layoutQueued && tiles.Count > 0 ? new Dictionary<string, List<Vector2>>(tiles) : [];
            this.layoutQueued |= layout.Count > 0;
            Interlocked.Increment(ref this.pending);
            this.PendingWrites = this.PendingWrites.ContinueWith(_ =>
            {
                try
                {
                    this.sampleUtc = utc;
                    this.Record(directory, areaId, areaHash, tileSize, layout, player, awake, sleeping, scanError, timing);
                }
                finally { Interlocked.Decrement(ref this.pending); }
            }, TaskScheduler.Default);
        }

        private void Record(string directory, string areaId, string areaHash, int tileSize,
            Dictionary<string, List<Vector2>> tiles, Vector2? player, WispObservation[] awake,
            WispObservation[]? sleeping, string? scanError, SurveyTiming timing)
        {
            if (this.Error != null) return;
            try
            {
                if (this.file == null)
                {
                    Directory.CreateDirectory(directory);
                    this.file = Path.Join(directory, $"altars-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.jsonl");
                    this.Write("area", new { areaId, areaHash, tileSize, keys = tiles.Count });
                }
                this.Write("timing", timing);
                if (!this.layoutWritten && tiles.Count > 0)
                {
                    this.Write("terrain", tiles.ToDictionary(k => k.Key,
                        k => k.Value.Select(v => new[] { (int)v.X, (int)v.Y })));
                    this.layoutWritten = true;
                }
                if (!this.blood && awake.Any(x => x.Classification.Kind == WispKind.Blood))
                {
                    this.Write("blood_wisp", true);
                    this.blood = true;
                }
                if (player is { } p && this.visited.Add(((int)MathF.Floor(p.X / 10), (int)MathF.Floor(p.Y / 10))))
                    this.Write("visited", new[] { p.X, p.Y });
                Observe(awake, "awake");
                if (sleeping != null)
                {
                    this.Write("scan", new { count = sleeping.Length, scanError });
                    Observe(sleeping, "sleeping");
                }
            }
            catch (Exception ex) { this.error = ex.Message; }

            void Observe(WispObservation[] items, string source)
            {
                foreach (var item in items)
                {
                    if (!WispClassifier.IsAltar(item.Classification) ||
                        !this.seen.Add((source, item.Id, item.Metadata, item.StateKnown, item.Consumed))) continue;
                    var pos = item.GridPosition;
                    this.Write("altar", new
                    {
                        source, item.Id, item.Metadata, item.ModelPath, item.Consumed, item.StateKnown,
                        grid = new[] { pos.X, pos.Y }, player = player is { } at ? new[] { at.X, at.Y } : null,
                        distance = player.HasValue ? (float?)Vector2.Distance(player.Value, pos) : null,
                    });
                }
            }
        }

        private void Write(string type, object data)
        {
            var line = JsonSerializer.Serialize(new { utc = this.sampleUtc, type, data }) + "\n";
            this.bytes += System.Text.Encoding.UTF8.GetByteCount(line);
            if (this.bytes > 8 * 1024 * 1024) throw new IOException("Altar survey reached 8 MiB.");
            File.AppendAllText(this.file!, line);
        }
    }
}
