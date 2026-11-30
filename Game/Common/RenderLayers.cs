namespace WriteOff.Game.Common;

/// <summary>
/// Render layer numbers, 1 to 20, shared by the nodes that draw on a layer and the cameras that show it.
/// </summary>
public static class RenderLayers
{
    /// <summary>Joint markers, which the scanner visor shows while its structure overlay is on.</summary>
    public const int StructureOverlay = 2;

    /// <summary>The bit mask that draws a node on <paramref name="layer"/> alone.</summary>
    public static uint Only(int layer) => 1u << (layer - 1);
}
