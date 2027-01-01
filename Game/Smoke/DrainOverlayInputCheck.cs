using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Actual held drain input cannot advance through the help overlay or its closing action.</summary>
internal static class DrainOverlayInputCheck
{
    private static readonly PartId Pump = new("pump");

    internal static async Task Check(BreakingBay bay, SceneTree tree)
    {
        await SmokeChecks.Tap(tree, ToolControls.SelectDrainKit);
        bay.Player.Velocity = Vector3.Zero;
        await BaySmoke.LookFrom(bay, new Vector3(-2, -1, 2.2f), new Vector3(-2, -2.5f, 1));
        var hand = bay.Player.Tools.Hand;
        SmokeChecks.ExpectEqual((hand.Job as DrainJob)?.Part, Pump, "the actual drainable pump");
        MouseDown();
        await SmokeChecks.PhysicsFrames(tree, 2);
        var progress = hand.Progress?.Fraction ?? 0;
        SmokeChecks.ExpectAbove(progress, 0, "the real held drain has started");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        await SmokeChecks.PhysicsFrames(tree, 12);
        SmokeChecks.ExpectEqual((hand.Progress?.Fraction ?? 0) > progress, false,
            "hidden held draining cannot advance");
        SmokeChecks.ExpectEqual(Oil(bay), 15.0, "the oil still in the pump behind the overlay");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.PhysicsFrames(tree, 4);
        SmokeChecks.ExpectEqual(hand.Progress?.Fraction ?? 0, 0f,
            "closing help cannot restart the stale held drain");
        await FreshDrain(bay, tree);
    }

    private static async Task FreshDrain(BreakingBay bay, SceneTree tree)
    {
        var hand = bay.Player.Tools.Hand;
        MouseUp();
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Input.IsActionPressed(ToolControls.UseTool), false, "physical mouse released");
        MouseDown();
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Input.IsActionPressed(ToolControls.UseTool), true, "fresh physical mouse held");
        SmokeChecks.ExpectAbove(hand.Progress?.Fraction ?? 0, 0, "fresh mouse starts the actual drain");
        await SmokeChecks.PhysicsFrames(tree, 95);
        MouseUp();
        SmokeChecks.ExpectEqual(Oil(bay), 0.0, "fresh deliberate drain removes the pump oil");
    }

    private static void MouseDown() =>
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });

    private static void MouseUp() =>
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });

    private static double Oil(BreakingBay bay) => bay.Ship.Graph.Part(Pump).Fluids.Sum(fluid => fluid.Mass);
}
