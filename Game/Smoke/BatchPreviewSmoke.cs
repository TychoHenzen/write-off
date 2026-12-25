using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the batch preview, opened over the day's price board: a mouse click on the second card docks
/// seed 2's hauler. Opened again, the
/// preview holds the first card in focus, every card shows its seed's words and ship, the next-role key shows one role
/// at a time and then every seed again, the arrow keys move the focus,
/// and Enter on the fifth card closes the preview on the bay with seed 5's hauler in the jaws.
/// </summary>
public partial class BatchPreviewSmoke : Node
{
    private const int SettleFrames = 60;

    // Seed 4 ends the first row of four cards, so right has to carry on from it to seed 5.
    private static readonly (string Action, int Seed)[] Moves =
    [
        ("ui_right", 2), ("ui_right", 3), ("ui_right", 4), ("ui_right", 5),
        ("ui_up", 1), ("ui_down", 5), ("ui_left", 4), ("ui_right", 5),
    ];

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        ExpectTitle("Seed 1: Halvorsen Yards, early, 55 m");
        await ClickDocksSeed2();
        await OpensOnSeed1();
        foreach (var (action, seed) in Moves)
        {
            await SmokeChecks.Tap(GetTree(), action);
            ExpectFocus(seed, action);
        }

        await AcceptDocksSeed5();
        SmokeChecks.Pass(this);
    }

    private async Task ClickDocksSeed2()
    {
        // The preview draws over the day's page, so the page takes no click meant for a card.
        await SmokeChecks.Tap(GetTree(), UiActions.PriceBoard);
        await SmokeChecks.Tap(GetTree(), UiActions.BatchPreview);
        var list = Bay.GetNode<SaveList>("SaveList");
        SmokeChecks.ExpectAbove(list.Layer, Bay.Batch.Layer, "the layer of the list of saves, over the preview's");
        SmokeChecks.ExpectAbove(Bay.Feedback.Layer, list.Layer, "the layer of the feedback form, over the list's");
        await SmokeGui.Click(GetTree(), Bay.Batch.Ships[1]);
        await ExpectDocked("Seed 2: Meridian Kinetic, middle, 62 m");
    }

    private async Task OpensOnSeed1()
    {
        await SmokeChecks.Tap(GetTree(), UiActions.BatchPreview);
        ExpectFocus(1, "the preview opens");
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        BatchCards.Expect(Bay.Batch, tunables);
        await BatchCards.CycleRoles(GetTree(), Bay.Batch, tunables);
        ExpectFocus(1, "the roles come round");
    }

    private async Task AcceptDocksSeed5()
    {
        await SmokeChecks.Tap(GetTree(), "ui_accept");
        await ExpectDocked("Seed 5: Halvorsen Yards, early, 55 m");
        var tunables = DataFiles.Load<GeneratorTunables>("generator.json");
        var built = GeneratedShipAssembly.Define(ShipGenerator.Generate(5, tunables), tunables);
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Parts.Count, built.Parts.Count, "the parts of the ship in the jaws");

        // Every odd seed gives the same parts, so the hauler after this one shows which seed the berth built from.
        await SmokeChecks.Tap(GetTree(), UiActions.NextHauler);
        ExpectTitle("Seed 6: Sato-Brandt, late, 62 m");
    }

    private async Task ExpectDocked(string title)
    {
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Batch.Visible, false, "whether the preview is still open");
        ExpectTitle(title);
    }

    private void ExpectTitle(string title) =>
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, title, "the HUD's title");

    private void ExpectFocus(int seed, string after) =>
        SmokeChecks.ExpectEqual(Bay.Batch.Ships[seed - 1].HasFocus(), true, $"seed {seed}'s focus after {after}");
}
