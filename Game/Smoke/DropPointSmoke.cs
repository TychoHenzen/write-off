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
/// A scripted check: the chute's field stops a drifting piece, a bin grades its load and names the worst piece, even
/// once the deck in it sleeps, and the rack refuses the pump until the drain kit empties it into the tank farm.
/// </summary>
public partial class DropPointSmoke : Node
{
    // Six seconds: the battery bank touches the chute at 2.4 s and the deck starts 2 m outside its bin. Each field
    // draws its piece in at about 1 m/s and stops it within a second or two.
    private const int CatchFrames = 360;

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

        // Gentle throws: the deck's far edge already overlaps the bin, and the battery bank drifts 3 m to the chute.
        var deck = DropSmoke.Place(Bay, Deck, DropSmoke.Center(Bay, "light_alloy_bin") + new Vector3(7, -1.5f, 0));
        deck.LinearVelocity = new Vector3(-1, 0, 0);
        var battery = DropSmoke.Place(Bay, Battery, DropSmoke.Center(Bay, "mixed_chute") - new Vector3(0, 0, 8));
        battery.LinearVelocity = new Vector3(0, 0, 1);
        DropSmoke.Place(Bay, Panel, DropSmoke.Center(Bay, "light_alloy_bin") + Above);
        DropSmoke.Place(Bay, Console, DropSmoke.Center(Bay, "parts_rack") + Above);
        DropSmoke.Place(Bay, Pump, DropSmoke.Center(Bay, "parts_rack") - Above);
        await SmokeChecks.PhysicsFrames(GetTree(), CatchFrames);

        ExpectCaught(Battery, "mixed_chute");
        ExpectCaught(Deck, "light_alloy_bin");
        DropSmoke.ExpectSignShows(Bay, "mixed_chute", "1 piece, 140 kg, pays as mixed scrap\nWorth 70 credits");
        ExpectBin(deck);
        var refusal = "pump still holds 15 kg hydraulic oil; drain it first";
        SmokeChecks.ExpectEqual(DropSmoke.Rack(Bay), $"console | {refusal}", "the rack's parts and refusals");
        await DrainPump();
        SmokeChecks.Pass(this);
    }

    private void ExpectCaught(PartId part, string point)
    {
        var speed = ((RigidBody3D)Bay.Ship.Bodies.Of(part)).LinearVelocity.Length();
        var center = DropSmoke.CenterOf(Bay, part);
        var inside = DropSmoke.Report<DropReport>(Bay, point).Point.Box.Contains(center.ToNumerics());
        SmokeChecks.ExpectBelow(speed, AtRest, $"{part}'s speed after the {point}");
        SmokeChecks.ExpectEqual(inside, true, $"whether {part} came to rest in the {point}, at {center}");
    }

    // Deck 1 is 300 kg of light alloy. The panel is 48 kg of it in 60 kg.
    private void ExpectBin(RigidBody3D deck)
    {
        SmokeChecks.ExpectEqual(deck.Sleeping, true, "whether the deck sleeps in its bin");
        var bin = DropSmoke.Report<BinReport>(Bay, "light_alloy_bin");
        var purity = (float)(bin.Graded?.Purity ?? 0);
        SmokeChecks.ExpectBelow(MathF.Abs(purity - (348f / 360)), 1e-5f, "the light alloy bin's purity's error");
        SmokeChecks.ExpectEqual(bin.Graded?.Grade, Grade.B, "the light alloy bin's grade");
        SmokeChecks.ExpectEqual(bin.Worst, Panel.Value, "the piece dragging the light alloy bin down");
        DropSmoke.ExpectSignShows(Bay, "light_alloy_bin", "grade B\nWorth 864 credits\nDragging");
    }

    // The drain kit, from 2 m behind the pump, in the ship's frame; then it checks what the rack and tank farm show.
    private async Task DrainPump()
    {
        var pump = Bay.Ship.ToLocal(Bay.Drops.ToGlobal(DropSmoke.CenterOf(Bay, Pump)));
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectDrainKit);
        await BaySmoke.LookFrom(Bay, pump + new Vector3(0, 0, 2), pump);
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, DrainFrames);
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        SmokeChecks.ExpectEqual(DropSmoke.Rack(Bay), "console, pump | ", "the rack's parts once the pump is drained");
        DropSmoke.ExpectSign(Bay, "parts_rack");
        var farm = DropSmoke.Report<TankReport>(Bay, "tank_farm").Text;
        SmokeChecks.ExpectEqual(farm, "Tank farm\n15 kg hydraulic oil\nWorth 60 credits", "the tank farm's report");
        SmokeChecks.ExpectEqual(Bay.Drops.GetNode<Label3D>("tank_farm_sign").Text, farm, "the tank farm's sign");
    }
}
