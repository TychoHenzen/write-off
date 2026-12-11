using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Ship;

/// <summary>
/// Adds to a pipe's mesh the fluid that leaked out of it and froze around the leak: a lump of ice in the fluid's own
/// colour that swells out of the pipe at one spot, with icicles hanging under it, while the rest of the pipe stays
/// bare. The spot comes from where the pipe sits, so the same ship has its leaks in the same places every time.
/// </summary>
public static class FrozenLeak
{
    /// <summary>
    /// Adds the frozen leak of the pipe in <paramref name="shape"/> to <paramref name="mesh"/>, as one surface drawn
    /// with <paramref name="look"/>'s frozen fluid in the colour of its surface, when it has a frozen leak to draw.
    /// </summary>
    public static void AddTo(ArrayMesh mesh, Prism shape, PartLook look)
    {
        if (look.Leak is not { } ice)
        {
            return;
        }

        var lump = new LeakLump(new RunLine(shape.Bounds()), LookColour.Of(look.Surface));
        TubeMesh.Commit(mesh, ice, [lump.Rings(), .. LeakIcicles.Under(lump)]);
    }
}
