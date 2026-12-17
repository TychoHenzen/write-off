using System.Linq;
using Godot;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of holding the strip control through two cuts: from the first cut on, a part is on its way to the
/// cargo net at every look, with its glow in the window, and the sign counts both parts.
/// </summary>
public partial class FieldHoldSmoke : Node
{
    // The first cut is done after 180 frames of holding. The looks run on past the second cut, which is 180 frames on.
    private const int FirstCutFrames = 185;
    private const int LookedFrames = 295;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleNet Net { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var run = new FieldStripRun(Hangar, Net);
        await run.Approach(tree);
        SlotChecks.ExpectSlotsApart();
        Input.ActionPress(UiActions.FieldStrip);
        await PhysicsFrames(tree, FirstCutFrames);
        await FlightChecks.ExpectOneAlwaysFlying(tree, Hangar.Craft, Net.Cargo, LookedFrames);
        Input.ActionRelease(UiActions.FieldStrip);
        ExpectEqual(Net.Net.Held.Count, 2, "the parts in the net after two cuts");
        ExpectEqual(Net.Cargo.Load.Meshes.Count(), 2, "the part meshes in the net after two cuts");
        ExpectEqual(Net.Cargo.Load.Arrived, 1, "the parts at rest in the net while the second is on its way");
        ExpectEqual(Net.Cargo.Sign.Text, Net.Net.Sign, "what the sign on the net says");
        ExpectEqual(Net.Cargo.Sign.Text.StartsWith("Cargo net: 2 parts, "), true, $"the sign {Net.Cargo.Sign.Text}");
        Pass(this);
    }
}
