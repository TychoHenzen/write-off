using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>What the air of a room does as it rushes out through a cut.</summary>
public static class Blowout
{
    /// <summary>
    /// The velocity, in metres a second in the ship's frame, that <paramref name="cut"/>, which blew a room out, gives
    /// what floats at <paramref name="at"/>, such as the player or a loose crate.
    /// </summary>
    // ASSUMPTION: the air rushes out through the cut, so it drives what is inside a room that blew out straight at the
    // cut, and what is outside straight away from it.
    public static Vector3 Shove(Severance cut, Vector3 at, HazardTunables hazards)
    {
        var away = Vector3.Normalize(at - cut.Severed.Position) * hazards.BlastSpeed;
        return cut.BlownSpaces.Any(space => space.Contains(at)) ? -away : away;
    }
}
