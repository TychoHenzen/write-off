using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The check of the maker capture inputs that docks the Sato-Brandt yacht and strips every clip from its salon
/// ceiling trim, throwing the trim down so the junction box behind it is clear in the next shot.
/// </summary>
public partial class MakersDevKeysSmoke : Node
{
    private static readonly PartId SalonTrim = new("salon6-ceiling-trim-1");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.Tap(GetTree(), "dev_dock_corvane_meridian");
        ExpectCorvaneHaulerWithMeridian();

        await SmokeChecks.Tap(GetTree(), "dev_dock_sato_yacht");
        ExpectTrimHeld();

        await SmokeChecks.Tap(GetTree(), "dev_strip_salon_trim");
        await ExpectTrimThrown();
        SmokeChecks.Pass(this);
    }

    private void ExpectCorvaneHaulerWithMeridian()
    {
        var ship = ShipGenerator.Generate(Bay.Berth.NextSeed - 1, Bay.Berth.Yard.Generator);
        SmokeChecks.ExpectEqual(ship.Stats.Maker, ShipMaker.CorvaneHaulage, "the refitted ship maker");
        SmokeChecks.ExpectEqual(ship.Stats.Role, ShipRole.Hauler, "the refitted ship role");
        SmokeChecks.ExpectEqual(
            ship.Modules.Any(module => module.Maker == ShipMaker.MeridianKinetic),
            true,
            "whether the refitted hauler has a Meridian module");
    }

    private void ExpectTrimHeld()
    {
        SmokeChecks.ExpectAbove(Bay.Ship.Graph.JointsOf(SalonTrim).Count, 0, "the clips holding the salon trim");
        SmokeChecks.ExpectEqual(
            Bay.Ship.Bodies.Of(SalonTrim) is StaticBody3D,
            true,
            "whether the salon trim is still part of the clamped ship");
    }

    private async Task ExpectTrimThrown()
    {
        var before = Bay.Ship.Bodies.Of(SalonTrim).GlobalPosition.Y;
        await SmokeChecks.PhysicsFrames(GetTree(), 5);
        var body = Bay.Ship.Bodies.Of(SalonTrim);

        SmokeChecks.ExpectEqual(Bay.Ship.Graph.JointsOf(SalonTrim).Count, 0, "the clips left on the salon trim");
        SmokeChecks.ExpectEqual(body is RigidBody3D, true, "whether the salon trim floats free");
        SmokeChecks.ExpectBelow(body.GlobalPosition.Y, before, "the salon trim after the throw");
    }
}
