using System;
using System.Linq;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_set_off_cuts</c> does: on the docked ship, the first joint whose cut sets a tank
/// alight is cut, and then the first joint whose cut blows a room out, so flames and an air jet show at once. The
/// smoke scene of the release uses it to skip the aiming. The capture shots do not, because the render check also
/// runs them on a base that lacks the input. A ship with no such joint shows nothing of that kind.
/// </summary>
public sealed class DevCuts(ShipView ship)
{
    /// <summary>Cuts the joint of a fuel tank, then the joint of a sealed room.</summary>
    public void SetOff()
    {
        if (!ship.Shown)
        {
            return;
        }

        Cut(cut => cut.Ignited);
        Cut(cut => cut.BlewOut);
    }

    private void Cut(Func<Severance, bool> wanted)
    {
        var graph = ship.Graph;
        var cut = graph.Joints.Select(joint => Severing.Sever(graph, joint.Id, 0)).FirstOrDefault(wanted);
        if (cut is not null)
        {
            ship.Apply(cut);
        }
    }
}
