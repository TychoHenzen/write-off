using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>Starting health and treatment counts for repeatable health captures.</summary>
public static class HealthDevKeys
{
    private readonly record struct ImpactStaging(double MassKg, float Scale, float Speed, float Distance);

    /// <summary>Adds setup-only health inputs with no player-facing key.</summary>
    public static void AddTo(StationStores stores)
    {
        DevKey.AddTo(stores, "dev_health_workshop", () => Change(stores, 60, 2));
        Set(stores, "dev_health_full", 100);
        DevKey.AddTo(stores, "dev_health_rescue", () => stores.Track(stores.Today with
        {
            Stored = stores.Today.Stored with
            {
                Health = 10,
                MedicalTreatments = 0,
                FoodKcal = 100000,
                WaterLitres = 1000,
                OxygenKg = 1000,
            },
        }));
        Set(stores, "dev_health_save", 60);
        DevKey.AddTo(stores, "dev_health_fresh_wreck", () => stores.Bay.Berth.DockSeed(1));
        DevKey.AddTo(stores, "dev_health_strip_skin", () => StripSkin(stores.Bay.Ship));
        DevKey.AddTo(stores, "dev_water_four", () => stores.Track(stores.Today with
        {
            Stored = stores.Today.Stored with { WaterLitres = 4 },
        }));
        DevKey.AddTo(stores, "dev_health_plate_impact", () => LaunchPlateImpact(stores));
        DevKey.AddTo(stores, "dev_health_cable_impact", () =>
            Callable.From(() => Launch(
                stores,
                new PartId("data-turn-in-quarters2"),
                new ImpactStaging(2.3, 0.1f, 6, 1))).CallDeferred());
    }

    private static void Set(StationStores stores, string action, double health) =>
        DevKey.AddTo(stores, action, () => Change(stores, health, 0));

    private static void Change(StationStores stores, double health, double treatments) =>
        stores.Track(stores.Today with
        {
            Stored = stores.Today.Stored with { Health = health, MedicalTreatments = treatments },
        });

    private static void Launch(
        StationStores stores,
        PartId partId,
        ImpactStaging staging)
    {
        var ship = stores.Bay.Ship;
        var piece = (RigidBody3D)ship.Bodies.Of(partId);
        var player = stores.Bay.Player;
        player.Velocity = Vector3.Zero;
        ship.Bodies.Free.Wake(piece);
        var direction = player.GlobalBasis.Z.Normalized();
        piece.Mass = (float)staging.MassKg;
        piece.Scale = Vector3.One * staging.Scale;
        piece.GravityScale = 0;
        piece.AngularVelocity = Vector3.Zero;
        var center = player.GlobalPosition - direction * staging.Distance;
        piece.GlobalPosition = center - piece.GlobalBasis * piece.CenterOfMass;
        piece.LinearVelocity = direction * staging.Speed;
        piece.Sleeping = false;
    }

    private static void LaunchPlateImpact(StationStores stores)
    {
        var ship = stores.Bay.Ship;
        var plate = new PartId("cargo3-hull-port-1");
        var joints = ship.Graph.JointsOf(plate).ToList();
        while (joints.Count > 0)
        {
            var joint = joints[0];
            ship.Apply(Severing.Sever(ship.Graph, joint.Id, 0));
            joints = ship.Graph.JointsOf(plate).ToList();
        }

        Launch(stores, plate, new ImpactStaging(400, 1, 1, 2.5f));
    }

    private static void StripSkin(ShipView ship)
    {
        var skin = ship.Graph.Parts.Where(part => SkinParts.Is(part.Id.Value)).Select(part => part.Id).ToList();
        var joints = skin.SelectMany(ship.Graph.JointsOf).DistinctBy(joint => joint.Id).ToList();
        foreach (var joint in joints)
        {
            ship.Apply(Severing.Sever(ship.Graph, joint.Id, 0));
        }

        ship.Discard([.. skin.Select(ship.Bodies.Of).OfType<RigidBody3D>().Distinct()]);
    }
}
