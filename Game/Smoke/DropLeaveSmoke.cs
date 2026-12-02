using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: a deck plate asleep in the light alloy bin shows on its sign, and once woken and moved out of
/// every field it leaves the bin's sign.
/// </summary>
public partial class DropLeaveSmoke : Node
{
    // The deck settles in the bin and sleeps well inside 1.5 s, then a sleeping piece is left alone for half a second.
    private const int SleepFrames = 90;
    private const int LaterFrames = 30;

    // 1.5 s for the deck to go to sleep again, 16 m up in the open bay.
    private const int LeaveFrames = 90;
    private const string Bin = "light_alloy_bin";

    private static readonly PartId Deck = new("deck-1");

    // 16 m above the bin is inside the bay (40 m high), clear of every field (the bin box tops out 3 m above its
    // centre) and of the hull.
    private static readonly Vector3 Away = new(0, 16, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Deck));
        var bin = DropSmoke.Center(Bay, Bin);
        var deck = DropSmoke.Place(Bay, Deck, bin);
        await SmokeChecks.PhysicsFrames(GetTree(), SleepFrames);

        SmokeChecks.ExpectEqual(deck.Sleeping, true, "whether the deck sleeps in its bin");
        SmokeChecks.ExpectEqual(DropSmoke.Report<BinReport>(Bay, Bin).Count, 1, "the pieces in the bin");
        DropSmoke.ExpectSign(Bay, Bin);
        var sign = Sign();
        await SmokeChecks.PhysicsFrames(GetTree(), LaterFrames);
        SmokeChecks.ExpectEqual(Sign(), sign, "the sign of a sleeping piece");

        // The survey follows a sleeping body only through a change the free pieces report, so wake it like the grapple.
        Bay.Ship.Bodies.Free.Wake(deck);
        DropSmoke.Place(Bay, Deck, bin + Away);
        await SmokeChecks.PhysicsFrames(GetTree(), LeaveFrames);

        SmokeChecks.ExpectEqual(DropSmoke.Report<BinReport>(Bay, Bin).Count, 0, "the pieces left in the bin");
        SmokeChecks.ExpectEqual(Sign(), "Light alloy bin\nEmpty", "the sign of the bin after the deck left");
        SmokeChecks.ExpectEqual(deck.Sleeping, true, "whether the deck sleeps again after it left");
        DropSmoke.ExpectFieldBodies(Bay, "after the deck left");
        SmokeChecks.Pass(this);
    }

    private string Sign() => Bay.Drops.GetNode<Label3D>($"{Bin}_sign").Text;
}
