using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs that dock one ship of each kind the makers and roles milestone added, so a capture need not click
/// through the batch preview to reach it. They have no key and no line in the controls file, and only a debug build
/// adds them. Each one docks the first seed that fits, in place of the ship in the jaws.
/// </summary>
public static class MakersDevKeys
{
    private const int SeedsSearched = 400;
    private const string StripSalonTrim = "dev_strip_salon_trim";

    private static readonly PartId SalonTrim = new("salon6-ceiling-trim-1");
    private static readonly GrappleTunables Grapple = DataFiles.Load<GrappleTunables>("grapple.json");

    /// <summary>
    /// Adds the keys <c>dev_dock_corvane_meridian</c>, a Corvane hauler with a Meridian module bolted on,
    /// <c>dev_dock_sato_yacht</c>, a Sato-Brandt yacht, <c>dev_strip_salon_trim</c>, which cuts and throws its salon
    /// trim clear, <c>dev_dock_tanker</c> and <c>dev_dock_liner</c>.
    /// </summary>
    public static void AddTo(StationStores stores)
    {
        // The bay builds its berth after the stores are ready, so each key reads it when it is pressed.
        var bay = stores.Bay;
        DevKey.AddTo(stores, "dev_dock_corvane_meridian", () => Dock(bay, CorvaneWithMeridian));
        DevKey.AddTo(stores, "dev_dock_sato_yacht", () => Dock(bay, SatoYacht));
        DevKey.AddTo(stores, StripSalonTrim, () => StripTrim(bay.Ship));
        DevKey.AddTo(stores, "dev_dock_tanker", () => Dock(bay, ship => ship.Stats.Role == ShipRole.Tanker));
        DevKey.AddTo(stores, "dev_dock_liner", () => Dock(bay, ship => ship.Stats.Role == ShipRole.Liner));
    }

    private static bool CorvaneWithMeridian(GeneratedShip ship) =>
        ship.Stats.Maker == ShipMaker.CorvaneHaulage
        && ship.Stats.Role == ShipRole.Hauler
        && ship.Modules.Any(module => module.Maker == ShipMaker.MeridianKinetic);

    private static bool SatoYacht(GeneratedShip ship) =>
        ship.Stats.Maker == ShipMaker.SatoBrandt && ship.Stats.Role == ShipRole.Yacht;

    private static void Dock(BreakingBay bay, Func<GeneratedShip, bool> fits)
    {
        var berth = bay.Berth;
        var seed = Enumerable.Range(1, SeedsSearched)
            .First(each => fits(ShipGenerator.Generate(each, berth.Yard.Generator)));
        berth.DockSeed(seed);
    }

    private static void StripTrim(ShipView ship)
    {
        if (!ship.Shown || !ship.Graph.Has(SalonTrim))
        {
            return;
        }

        var trim = new PartCutter(ship).CutFree(part => part.Id == SalonTrim);
        if (trim is null)
        {
            return;
        }

        var body = PieceBodies.Woken(ship.Bodies, SalonTrim);
        body.LinearVelocity = Vector3.Down * Grapple.ThrowSpeed;
        body.AngularVelocity = Vector3.Zero;
    }
}
