using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>What the air of a room does as it rushes out through a cut.</summary>
public static class Blowout
{
    /// <summary>
    /// The velocity, in metres a second in the ship's frame, that <paramref name="cut"/>, which blew a room out, gives
    /// a player at <paramref name="player"/>.
    /// </summary>
    // ASSUMPTION: the air rushes out through the cut, so it drives the player straight away from the cut.
    public static Vector3 Shove(Severance cut, Vector3 player, HazardTunables hazards) =>
        Vector3.Normalize(player - cut.Severed.Position) * hazards.BlastSpeed;
}
