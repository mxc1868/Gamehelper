namespace ShowMeWisp
{
    using System.Numerics;

    internal static class WispBoxSizing
    {
        internal static float Scale(WispClassification classification, ShowMeWispSettings settings) =>
            !settings.ScaleWispBoxes || !WispClassifier.IsResource(classification.Kind) ? 1 : classification.Size switch
            {
                WispSize.Small => settings.SmallWispScale,
                WispSize.Medium => settings.MediumWispScale,
                WispSize.Big => settings.BigWispScale,
                _ => 1,
            };

        internal static float MapSize(WispClassification classification, ShowMeWispSettings settings) =>
            WispClassifier.IsAltar(classification) ? settings.AltarMarkerSize : settings.MarkerSize * Scale(classification, settings);

        internal static Vector3 GroundSize(WispObservation item, ShowMeWispSettings settings) =>
            WispClassifier.IsAltar(item.Classification) ? AltarBounds(item.Bounds) :
            item.Classification.Kind == WispKind.Chest ? item.Bounds :
                new Vector3(settings.GroundWidth, settings.GroundWidth, settings.GroundHeight) * Scale(item.Classification, settings);

        private static Vector3 AltarBounds(Vector3 bounds) =>
            bounds.X is > 0 and <= 1000 && bounds.Y is > 0 and <= 1000 && bounds.Z is > 0 and <= 1000
                ? Vector3.Max(bounds, new Vector3(50, 50, 75)) : new Vector3(50, 50, 75);
    }
}
