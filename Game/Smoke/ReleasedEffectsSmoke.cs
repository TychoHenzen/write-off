using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the debug input <c>dev_set_off_cuts</c> sets a fuel tank alight and blows a room out, and while
/// both still show the player lets the jaws go (J). The flames, the air jet and their lights leave with the ship. Then
/// the next hauler docks, a fire and a jet are set off on it again, and the key for the next hauler (N) leaves none of
/// them on the new ship.
/// </summary>
public partial class ReleasedEffectsSmoke : Node
{
    // A second of the 3 s of fire and the 2 s of air in Data/hazards.json, at 60 physics frames a second.
    private const int StillShowingFrames = 60;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SetOff();
        await SmokeChecks.PhysicsFrames(tree, StillShowingFrames);
        ExpectShowing("1 s after the cuts, with the ship held");
        var graph = Bay.Ship.Graph;

        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        ExpectNone("after the jaws let go");
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, false, "whether a ship is shown after the jaws let go");
        SmokeChecks.ExpectEqual(Bay.Ship.Graph, graph, "the ship's graph after the jaws let go");

        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, true, "whether the next hauler is shown");
        await SetOff();
        ExpectShowing("right after the cuts on the next hauler");

        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        ExpectNone("on the hauler docked in place of the burning one");
        SmokeChecks.ExpectEqual(Bay.Ship.Shown, true, "whether the replacing hauler is shown");
        SmokeChecks.Pass(this);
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
        var lights = Bay.Ship.FindChildren("*", nameof(OmniLight3D), true, false).Count;
        SmokeChecks.ExpectEqual(lights, 0, $"the lights of fire and air {when}");
    }

    private List<CutFire> Fires() => Bay.Ship.GetChildren().OfType<CutFire>().ToList();

    private List<BlowoutJet> Jets() => Bay.Ship.GetChildren().OfType<BlowoutJet>().ToList();
}
