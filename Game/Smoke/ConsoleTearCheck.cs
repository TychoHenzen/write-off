using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The check of the debug inputs <c>dev_console_last_bolt</c> and <c>dev_tear_console</c>, which the capture tool's
/// <c>tear.json</c> presses for the E11 shots. The first leaves the bridge console of the generated hauler of seed 1 on
/// its last bolt at 80% condition, and the second tears it loose at 60% with the tool panel reading its torn worth.
/// </summary>
public static class ConsoleTearCheck
{
    // In the ship's frame: an eye in the aisle beside the chair and the face of the console.
    private static readonly Vector3 Eye = new(1.5f, -1.2f, -23.9f);
    private static readonly Vector3 Face = new(0.6f, -2.4f, -25.67f);

    /// <summary>Presses both inputs in turn and checks the console after each.</summary>
    public static async Task Expect(BreakingBay bay)
    {
        await ExpectLastBolt(bay);
        await ExpectTorn(bay);
    }

    private static async Task ExpectLastBolt(BreakingBay bay)
    {
        var console = ConsoleBolts.Console;

        // The driver has already cut the console down to one bolt, so only the input's own change can set 80%.
        while (bay.Ship.Graph.JointsOf(console).Count > 1)
        {
            bay.Ship.Apply(Severing.Sever(bay.Ship.Graph, bay.Ship.Graph.JointsOf(console)[0].Id, 0));
        }

        SmokeChecks.ExpectEqual(
            bay.Ship.Graph.Part(console).Condition == 0.8,
            false,
            "whether the console wore 80% before the input");

        await SmokeChecks.Tap(bay.GetTree(), "dev_console_last_bolt");
        SmokeChecks.ExpectEqual(bay.Ship.Graph.JointsOf(console).Count, 1, "the bolts holding the console at arrival");
        SmokeChecks.ExpectEqual(bay.Ship.Graph.Part(console).Condition, 0.8, "the console's condition at arrival");
    }

    private static async Task ExpectTorn(BreakingBay bay)
    {
        var console = ConsoleBolts.Console;

        await SmokeChecks.Tap(bay.GetTree(), "dev_tear_console");
        await BaySmoke.LookFrom(bay, Eye, Face);

        SmokeChecks.ExpectEqual(bay.Ship.Graph.JointsOf(console).Count, 0, "the bolts still holding the console");
        SmokeChecks.ExpectEqual(
            Math.Round(bay.Ship.Graph.Part(console).Condition, 6),
            0.6,
            "the torn console's condition");
        SmokeChecks.ExpectEqual(bay.Ship.Bodies.Of(console) is RigidBody3D, true, "whether the console floats free");
        SmokeChecks.ExpectEqual(
            bay.Player.Tools.Readout.Split('\n')[^1],
            "Part value 465 credits at 60% condition, scrap value 258 credits",
            "the tool panel's line on the torn console");
    }
}
