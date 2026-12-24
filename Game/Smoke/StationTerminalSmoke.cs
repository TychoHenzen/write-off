using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Station;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the registry in the real bay. With a Halvorsen hauler in the jaws that wears a Meridian ship's
/// serial, the station terminal's screen names the hauler and lists its hull plate with the registry's entry. A player
/// who aims at that plate inside the bridge reads the same entry on the tool panel. Once the jaws are empty, the
/// screen says that no ship is in them.
/// </summary>
public partial class StationTerminalSmoke : Node
{
    private const int SeedsSearched = 400;
    private const int SettleFrames = 5;
    private const string PlateId = "hull-serial-plate";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public StationTerminal Terminal { get; set; } = null!;

    public override async void _Ready()
    {
        Bay.Berth.DockSeed(SwappedSeed());
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);

        var ship = Bay.Berth.Fitting.Docked!.Ship;
        var plate = ship.Parts.Single(part => part.Id == PlateId);
        var lines = Terminal.Screen.Text.Split('\n');
        SmokeChecks.ExpectEqual(lines[1], $"In the jaws: {ship.Name}", "the terminal's line naming the ship");
        SmokeChecks.ExpectEqual(lines[2], $"Hull plate: {plate.Registry}", "the terminal's line on the hull plate");
        SmokeChecks.ExpectEqual(lines[2].Contains("active under a new name"), true, "the entry says it is active");

        var middle = plate.Center.ToGodot();
        await BaySmoke.LookFrom(Bay, middle + new Vector3(0, 0, 1.5f), middle);
        SmokeChecks.ExpectEqual(
            Bay.Player.Tools.Readout.Split('\n').Last(),
            $"Registry: {plate.Registry}",
            "the tool panel's line on the hull plate");

        Bay.Berth.Clear();
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        SmokeChecks.ExpectEqual(Terminal.Screen.Text, RegistryScreen.Empty, "the terminal's words with the jaws empty");
        SmokeChecks.Pass(this);
    }

    // The first odd seed, which is a Halvorsen hauler, that the generator builds as it is and whose plate is swapped.
    private static int SwappedSeed()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        return Enumerable.Range(0, SeedsSearched).Select(step => (tunables.Seed | 1) + (2 * step))
            .First(seed => IsSwapped(ShipGenerator.Generate(seed, tunables), seed));
    }

    private static bool IsSwapped(GeneratedShip ship, int seed) =>
        ship.Seed == seed && ship.Plate.Entry.Contains("active under a new name", StringComparison.Ordinal);
}
