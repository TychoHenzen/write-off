using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the flames, air jet and flights a cut sets off leave with the ship, whether the jaws let go (J) or
/// the next hauler docks (N), even when a piece the blowout threw stays in the bay, and a free piece not kept goes too.
/// </summary>
public partial class ReleasedEffectsSmoke : Node
{
    // A second of the 3 s of fire and the 2 s of air in Data/hazards.json, at 60 physics frames a second.
    private const int StillShowingFrames = 60;

    // Past the 300 frames after which a flight gives up; a smoke scene stops at 600 frames.
    private const int AfterFlightFrames = 310;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await ReleaseBurningShip(tree);
        await ReplaceBurningShip(tree);
        await KeepAThrownPiece(tree);
        await ReleasedPieceChecks.Expect(tree, Bay.Ship);
        SmokeChecks.Pass(this);
    }

    private async Task ReleaseBurningShip(SceneTree tree)
    {
        await SetOff();
        await SmokeChecks.PhysicsFrames(tree, StillShowingFrames);
        ExpectShowing("1 s after the cuts, with the ship held");
        var graph = Bay.Ship.Graph;

        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        ExpectNone("after the jaws let go");
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, false, "whether a ship is shown after the jaws let go");
        SmokeChecks.ExpectEqual(Bay.Ship.Graph, graph, "the ship's graph after the jaws let go");
    }

    private async Task ReplaceBurningShip(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, true, "whether the next hauler is shown");
        await SetOff();
        ExpectShowing("right after the cuts on the next hauler");

        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        ExpectNone("on the hauler docked in place of the burning one");
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, true, "whether the replacing hauler is shown");
    }

    // The jaws let go before the flight of a thrown piece ends, and the piece stays in the bay.
    private async Task KeepAThrownPiece(SceneTree tree)
    {
        EffectNodes.ThrowAPiece(Bay.Ship);
        SmokeChecks.ExpectAbove(Flights().Count, 0, "the flights of the pieces the blowout threw");
        var kept = Bay.Ship.Bodies.Free.All.ToList();
        Bay.Ship.Clear(kept);
        ExpectNone("after the jaws let go with the thrown pieces kept");
        await SmokeChecks.PhysicsFrames(tree, AfterFlightFrames);
        ExpectNone("after the flights would have ended");
        SmokeChecks.ExpectEqual(kept.All(IsInstanceValid), true, "whether the kept pieces are still in play");
    }

    // The debug input of the capture tool cuts a fuel tank and a sealed room, the way a player cuts them.
    private Task SetOff() => SmokeChecks.Tap(GetTree(), "dev_set_off_cuts");

    private void ExpectShowing(string when)
    {
        SmokeChecks.ExpectAbove(Fires().Count, 0, $"the fires {when}");
        SmokeChecks.ExpectAbove(Jets().Count, 0, $"the air jets {when}");
        SmokeChecks.ExpectEqual(Fires().Any(fire => fire.Cover.Emitting), true, $"whether the flames burn {when}");
        SmokeChecks.ExpectEqual(Jets().Any(jet => jet.Air.Emitting), true, $"whether the air rushes {when}");
    }

    private void ExpectNone(string when)
    {
        SmokeChecks.ExpectEqual(Fires().Count, 0, $"the fires {when}");
        SmokeChecks.ExpectEqual(Jets().Count, 0, $"the air jets {when}");
        SmokeChecks.ExpectEqual(Flights().Count, 0, $"the flights {when}");
        var lights = Bay.Ship.FindChildren("*", nameof(OmniLight3D), true, false).Count;
        SmokeChecks.ExpectEqual(lights, 0, $"the lights of fire and air {when}");
    }

    private List<CutFire> Fires() => EffectNodes.Under<CutFire>(Bay.Ship);

    private List<BlowoutJet> Jets() => EffectNodes.Under<BlowoutJet>(Bay.Ship);

    private List<Flight> Flights() => EffectNodes.Under<Flight>(Bay.Ship);
}
