using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The check of the debug input <c>dev_pump_arrival_condition</c>, which the capture tool's <c>tear.json</c> presses
/// before the E12 shots. It leaves the pump of the generated hauler of seed 1 on its two bolts, where it stands, at 80%
/// condition, and aimed at it the tool panel reads "Part value 372 credits at 80% condition, scrap value 155 credits".
/// </summary>
public static class PumpArrivalCheck
{
    // In the ship's frame: an eye in the reactor room and the pump the E12 shots aim at.
    private static readonly Vector3 Eye = new(0.4f, -1.9f, 14.2f);
    private static readonly Vector3 Face = new(-1.7f, -2.4f, 16.35f);

    /// <summary>Presses the input and checks the pump and the panel aimed at it.</summary>
    public static async Task Expect(BreakingBay bay)
    {
        var pump = PumpArrival.Pump;
        var stood = bay.Ship.Bodies.Of(pump).GlobalPosition;

        await SmokeChecks.Tap(bay.GetTree(), "dev_pump_arrival_condition");
        await BaySmoke.LookFrom(bay, Eye, Face);

        SmokeChecks.ExpectEqual(bay.Ship.Graph.Part(pump).Condition, 0.8, "the pump's condition at arrival");
        SmokeChecks.ExpectEqual(bay.Ship.Graph.JointsOf(pump).Count, 2, "the bolts holding the pump");
        SmokeChecks.ExpectEqual(bay.Ship.Bodies.Of(pump).GlobalPosition, stood, "where the pump stands");
        SmokeChecks.ExpectEqual(
            bay.Player.Tools.Readout.Split('\n')[^1],
            "Part value 372 credits at 80% condition, scrap value 155 credits",
            "the tool panel's line on the pump");
    }
}
