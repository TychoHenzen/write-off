using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: five parts are cut free and put in place. Deck 1 and a port panel rest in the light alloy bin, the
/// console and the pump in the parts rack, and the battery bank drifts at 2 m/s into the mixed chute. The chute's field
/// brings it to rest inside, the bin grades its load by mass and names the panel, and the rack takes the console but
/// refuses the pump until the drain kit pumps its oil into the tank farm.
/// </summary>
public partial class DropPointSmoke : Node
{
    // Four seconds: the battery bank reaches the chute at 1.5 s, and the field has 2.5 s to stop it.
    private const int CatchFrames = 240;

    // 1.3 s for the drain kit to hook up and pump 15 kg, with a few frames to spare.
    private const int DrainFrames = 95;
    private const float AtRest = 0.05f;

    private static readonly PartId Deck = new("deck-1");
    private static readonly PartId Panel = new("panel-port-1a");
    private static readonly PartId Console = new("console");
    private static readonly PartId Pump = new("pump");
    private static readonly PartId Battery = new("battery-bank");
    private static readonly Vector3 Above = new(0, 1.5f, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        foreach (var part in new[] { Deck, Panel, Console, Pump, Battery })
        {
            BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(part));
        }

        DropSmoke.Place(Bay, Deck, DropSmoke.Center(Bay, "light_alloy_bin") - Above);
        DropSmoke.Place(Bay, Panel, DropSmoke.Center(Bay, "light_alloy_bin") + Above);
        DropSmoke.Place(Bay, Console, DropSmoke.Center(Bay, "parts_rack") + Above);
        DropSmoke.Place(Bay, Pump, DropSmoke.Center(Bay, "parts_rack") - Above);
        var battery = DropSmoke.Place(Bay, Battery, DropSmoke.Center(Bay, "mixed_chute") - new Vector3(0, 0, 8));
        battery.LinearVelocity = new Vector3(0, 0, 2);
        await SmokeChecks.PhysicsFrames(GetTree(), CatchFrames);

        ExpectCaught(battery);
        ExpectBin();
        var refusal = "pump still holds 15 kg hydraulic oil; drain it first";
        SmokeChecks.ExpectEqual(DropSmoke.Rack(Bay), $"console | {refusal}", "the rack's parts and refusals");
        await DrainPump();
        SmokeChecks.ExpectEqual(DropSmoke.Rack(Bay), "console, pump | ", "the rack's parts once the pump is drained");
        var farm = DropSmoke.Report<TankReport>(Bay, "tank_farm").Text;
        SmokeChecks.ExpectEqual(farm, "Tank farm\n15 kg hydraulic oil", "the tank farm's report");
        SmokeChecks.ExpectEqual(Bay.Drops.GetNode<Label3D>("tank_farm_sign").Text, farm, "the tank farm's sign");
        SmokeChecks.Pass(this);
    }

    private void ExpectCaught(RigidBody3D battery)
    {
        var chute = DropSmoke.Report<ChuteReport>(Bay, "mixed_chute");
        var center = DropSmoke.CenterOf(Bay, Battery);
        SmokeChecks.ExpectBelow(battery.LinearVelocity.Length(), AtRest, "the battery bank's speed after the chute");
        SmokeChecks.ExpectEqual(chute.Count, 1, "the pieces in the mixed chute");
        var inside = chute.Point.Box.Contains(center.ToNumerics());
        SmokeChecks.ExpectEqual(inside, true, $"whether the battery bank came to rest in the chute, at {center}");
    }

    // Deck 1 is 300 kg of light alloy. The panel is 48 kg of it in 60 kg.
    private void ExpectBin()
    {
        var bin = DropSmoke.Report<BinReport>(Bay, "light_alloy_bin");
        var purity = (float)(bin.Graded?.Purity ?? 0);
        SmokeChecks.ExpectBelow(MathF.Abs(purity - (348f / 360)), 1e-5f, "the light alloy bin's purity's error");
        SmokeChecks.ExpectEqual(bin.Graded?.Grade, Grade.B, "the light alloy bin's grade");
        SmokeChecks.ExpectEqual(bin.Worst, Panel.Value, "the piece dragging the light alloy bin down");
    }

    // The drain kit, from 2 m behind the pump, in the ship's frame.
    private async Task DrainPump()
    {
        var pump = Bay.Ship.ToLocal(Bay.Drops.ToGlobal(DropSmoke.CenterOf(Bay, Pump)));
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectDrainKit);
        await BaySmoke.LookFrom(Bay, pump + new Vector3(0, 0, 2), pump);
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, DrainFrames);
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
    }
}
