using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;

namespace WriteOff.Game.Bay;

/// <summary>
/// The shredder's hopper: the free pieces tipped into it wait there, and on a night the shredder runs it sorts them
/// into the bins' stock. The pieces it sorts are gone from the bay, and the metal they gave is in the bins.
/// </summary>
public sealed class ShredderHopper(DropSurvey survey, SurveyFeed feed, ShredderStock stock)
{
    /// <summary>What the shredder has sent to the bins, which the bins' reports add to their pieces.</summary>
    public ShredderStock Stock => stock;

    /// <summary>
    /// Sorts what the hopper holds as <paramref name="shredder"/> does, sends the result to the bins' stock, and
    /// returns the bodies of the pieces it used up, for the caller to take out of the bay.
    /// </summary>
    public IReadOnlyList<RigidBody3D> Shred(ShredderTunables shredder)
    {
        var pieces = survey.InHopper();
        stock.Add(shredder.Shred(pieces));
        return feed.BodiesOf(pieces);
    }
}
