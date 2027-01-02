namespace ShowMeWisp
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Numerics;

    internal readonly record struct WildwoodEvent(Vector2 Grid, string Key, string Label)
    {
        internal bool ConfirmedBy(WispObservation item) => this.Key == "event.omen" &&
            item.Classification.LabelKey == "marker.omen" && Vector2.DistanceSquared(this.Grid, item.GridPosition) <= 35 * 35;
    }

    internal static class WildwoodTerrain
    {
        private const string Woods = "Metadata/Terrain/Woods/";
        private const string Features = Woods + "Woods/AzmeriLeague/Features/";
        private const string Blank = "Metadata/Terrain/forced_blank.tdtx:0-y:0";
        private static readonly (string Prefix, int Width, string Key, string Label)[] FeaturesByPath =
        [
            (Features + "boneyard01_01.tdtx:", 6, "event.bones", "Boneyard"),
            (Features + "stonehenge01_01.tdtx:", 6, "event.henge", "Treant circle"),
            (Features + "sticks_in_mud.tdtx:", 3, "event.huts", "Huts"),
            (Woods + "Woods/WinterCursed/OrbFeature_01.tdtx:", 3, "event.orb", "Saplings"),
            ("Metadata/Terrain/Jungle/JungleExterior/Fills/JungleGroundPuddle_01.tdtx:", 3, "event.swamp", "Swamp"),
        ];

        // Only distinctive connected footprints. Small blank squares and strips recur in unrelated rooms.
        private static readonly Dictionary<string, (string Key, string Label)> Patterns = BuildPatterns();

        internal static List<WildwoodEvent> Find(Dictionary<string, List<Vector2>> tiles, int step)
        {
            var results = new List<WildwoodEvent>();
            if (step <= 0) return results;
            var min = new Vector2(float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity);
            foreach (var (path, locations) in tiles)
            {
                if (!path.StartsWith(Woods + "OldForest", StringComparison.OrdinalIgnoreCase) &&
                    !path.StartsWith(Features, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var pos in locations)
                {
                    min = Vector2.Min(min, pos);
                    max = Vector2.Max(max, pos);
                }
            }

            // Wildwood shares the host map's terrain table. Only accept generic tiles inside
            // the observed 60 x 60 forest, never elsewhere in the parent map.
            bool bounded = max - min == new Vector2(59 * step);
            bool Inside(Vector2 p) => bounded && p.X >= min.X && p.Y >= min.Y && p.X <= max.X && p.Y <= max.Y;
            foreach (var feature in FeaturesByPath)
            {
                var cells = new HashSet<Vector2>();
                foreach (var (path, locations) in tiles)
                    if (path.StartsWith(feature.Prefix, StringComparison.OrdinalIgnoreCase))
                        foreach (var p in locations)
                            if (Inside(p) || feature.Prefix.StartsWith(Features, StringComparison.Ordinal)) cells.Add(p);
                foreach (var group in Groups(cells, step))
                {
                    var (lo, hi) = Bounds(group);
                    if (group.Count == feature.Width * feature.Width && hi - lo == new Vector2((feature.Width - 1) * step))
                        results.Add(new((lo + hi + new Vector2(step)) / 2, feature.Key, feature.Label));
                }
            }

            if (!bounded || !tiles.TryGetValue(Blank, out var blanks)) return results;
            foreach (var group in Groups(blanks.Where(Inside).ToHashSet(), step))
            {
                if (group.Count is < 5 or > 19) continue;
                var (lo, hi) = Bounds(group);
                if (hi.X - lo.X >= 6 * step || hi.Y - lo.Y >= 6 * step) continue;
                if (Patterns.TryGetValue(Signature(group, step), out var match))
                    results.Add(new((lo + hi + new Vector2(step)) / 2, match.Key, match.Label));
            }
            return results;
        }

        private static IEnumerable<List<Vector2>> Groups(HashSet<Vector2> cells, int step)
        {
            Vector2[] offsets = [new(step, 0), new(-step, 0), new(0, step), new(0, -step)];
            foreach (var start in cells.ToArray())
            {
                if (!cells.Remove(start)) continue;
                var group = new List<Vector2> { start };
                for (int i = 0; i < group.Count; i++)
                    foreach (var offset in offsets)
                        if (cells.Remove(group[i] + offset)) group.Add(group[i] + offset);
                yield return group;
            }
        }

        private static (Vector2 Lo, Vector2 Hi) Bounds(List<Vector2> points) =>
            (points.Aggregate(Vector2.Min), points.Aggregate(Vector2.Max));

        private static string Signature(List<Vector2> points, int step)
        {
            var (lo, _) = Bounds(points);
            return string.Join(",", points.Select(p => (int)((p.Y - lo.Y) / step) * 6 + (int)((p.X - lo.X) / step)).Order());
        }

        private static Dictionary<string, (string, string)> BuildPatterns()
        {
            var patterns = new Dictionary<string, (string, string)>();
            Add("event.ambush", "Ambush", "####", "####", "#####", "#####");
            Add("event.ambush", "Ambush", ".####", ".####", ".####", "#####", "##...");
            Add("event.wolves", "Wolves", "####", "####", "####", "####");
            Add("event.dust", "Wisp pile", "###...", "###...", "######", "#.....");
            Add("event.omen", "Possible Omen Altar", "###", "###", ".#.");
            Add("event.omen", "Possible Omen Altar", "###", "#..", "#..");
            return patterns;

            void Add(string key, string label, params string[] rows)
            {
                var points = new List<Vector2>();
                for (int y = 0; y < rows.Length; y++)
                    for (int x = 0; x < rows[y].Length; x++)
                        if (rows[y][x] == '#') points.Add(new(x, y));
                for (int i = 0; i < 4; i++)
                {
                    patterns[Signature(points, 1)] = (key, label);
                    points = points.Select(p => new Vector2(-p.Y, p.X)).ToList();
                }
            }
        }
    }
}
