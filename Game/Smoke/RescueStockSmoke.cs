using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the rescue spares the sorted stock: a deck in its bin, the console and the drained pump on
/// the parts rack, and the pump's oil in the tank farm. The suit air runs out, and the next morning the wreck in the
/// jaws and a piece adrift are gone, and the stock is all still there.
/// </summary>
public partial class RescueStockSmoke : Node
{
    private const string NextMorning = "Day 7";

    // 1.3 s for the drain kit to hook up and pump 15 kg, with a few frames to spare.
    private const int DrainFrames = 95;

    // At a twelfth of a second of play a frame, the rescue must come within 12 s of the key.
    private const double Speed = 5;
    private const int RescueFrames = 144;

    // Half a second for the fields and the signs to show what the rescue left.
    private const int SettleFrames = 30;

    private static readonly PartId Deck = new("deck-1");
    private static readonly PartId Console = new("console");
    private static readonly PartId Pump = new("pump");
    private static readonly PartId Battery = new("battery-bank");
    private static readonly Vector3 Above = new(0, 1.5f, 0);

    // Just above the hull's roof, in the bay's frame: clear of every drop point's field and of the hull.
    private static readonly Vector3 Adrift = new(0, 0, -10);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SortStock();
        var adrift = DropSmoke.Place(Bay, Battery, Adrift);
        var wreck = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        var stock = Stock();

        await StationChecks.EndDays(tree, 5);
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
        for (var frame = 0; frame < RescueFrames && StationChecks.PanelLine(Bay, NextMorning) is null; frame++)
        {
            await StationChecks.PlayFast(tree, Speed, 1);
        }

        SmokeChecks.ExpectEqual(StationChecks.PanelLine(Bay, NextMorning), NextMorning, "the panel's day");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, false, "whether the jaws still hold the wreck");
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, "The jaws are empty", "the HUD's title after the rescue");
        SmokeChecks.ExpectEqual(IsInstanceValid(wreck), false, "whether the wreck's body is still in the bay");
        SmokeChecks.ExpectEqual(IsInstanceValid(adrift), false, "whether the piece adrift is still in the bay");
        SmokeChecks.ExpectEqual(Stock(), stock, "the sorted stock after the rescue");
        SmokeChecks.Pass(this);
    }

    // Puts the deck in its bin and two parts on the rack, and pumps the pump's oil into the tank farm.
    private async Task SortStock()
    {
        Array.ForEach([Deck, Console, Pump, Battery], part => BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(part)));
        DropSmoke.Place(Bay, Deck, DropSmoke.Center(Bay, "light_alloy_bin"));
        DropSmoke.Place(Bay, Console, DropSmoke.Center(Bay, "parts_rack") + Above);
        DropSmoke.Place(Bay, Pump, DropSmoke.Center(Bay, "parts_rack") - Above);
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectDrainKit);
        var pump = Bay.Ship.ToLocal(Bay.Drops.ToGlobal(DropSmoke.CenterOf(Bay, Pump)));
        await BaySmoke.LookFrom(Bay, pump + (Vector3.Back * 2), pump);
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, DrainFrames);
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        foreach (var held in new[] { "bin|1 piece, 300 kg", "rack|2 parts: console, pump", "farm|15 kg hydraulic oil" })
        {
            SmokeChecks.ExpectEqual(Stock().Contains(held), true, $"whether \"{held}\" is in the stock {Stock()}");
        }
    }

    // What every drop point's sign reads, on one line, and how many pieces lie in their fields.
    private string Stock()
    {
        var signs = Bay.Drops.GetChildren().OfType<Label3D>().Select(sign => sign.Text.Replace('\n', '|'));
        return $"{string.Join("; ", signs)}; {Bay.Drops.Caught().Count()} pieces";
    }
}
