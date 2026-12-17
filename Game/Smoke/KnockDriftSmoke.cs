using System;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that a gentle touch costs a part nothing: the console, cut free and drifting into the parts rack
/// at 0.5 m/s, is drawn in with its 80% condition, and the rack's sign reads what it is worth at that condition.
/// </summary>
public partial class KnockDriftSmoke : Node
{
    // Six seconds for the rack's field to slow the console and the sign to read it.
    private const int CatchFrames = 360;

    private static readonly PartId Console = new("console");

    // In the bay's frame, from the rack's centre: 4.2 m to port, which is 1.2 m clear of the rack's box once the
    // console's half width is taken off. It drifts to starboard.
    private static readonly Vector3 DriftFrom = new(-4.2f, 0, 0);
    private static readonly Vector3 Drift = new(0.5f, 0, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Console));
        var console = DropSmoke.Place(Bay, Console, DropSmoke.Center(Bay, "parts_rack") + DriftFrom);
        console.LinearVelocity = Bay.Drops.GlobalBasis * Drift;
        await SmokeChecks.PhysicsFrames(GetTree(), CatchFrames);

        SmokeChecks.ExpectEqual(
            (int)Math.Round(Bay.Ship.Graph.Part(Console).Condition * 100),
            80,
            "the drifting console's condition, in percent");
        DropSmoke.ExpectSignShows(Bay, "parts_rack", "1 part: console\nWorth 684 credits");
        SmokeChecks.Pass(this);
    }
}
