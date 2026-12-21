using System.Numerics;
using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.Core.Survival;

namespace WriteOff.UnitTests.Support;

/// <summary>A generated hauler after a player has worked on it, and a save of a game in the middle of that.</summary>
internal static class Worked
{
    public static StructureGraph Made => Hauled.Graph(1);

    /// <summary>The hauler with a plate sliced, a wet part drained, a part worn and a joint cut.</summary>
    public static StructureGraph Ship
    {
        get
        {
            var made = Made;
            var plate = made.Parts.First(part => part.Kind == PartKind.Plate);
            var sliced = Slicing.Slice(made, new PartSlice(plate.Id, AcrossLongestSide(plate)), 0.5).Graph;
            var wet = sliced.Parts.First(part => part.Fluids.Count > 0);
            var drained = Draining.Drain(sliced, wet.Id).Graph;
            var worn = drained.Parts.Select(part => part.Id == wet.Id ? part with { Condition = 0.4 } : part);
            var graph = new StructureGraph(drained.Keel, worn, drained.Joints);
            return Severing.Sever(graph, graph.Joints[0].Id, 0.2).Graph;
        }
    }

    public static SavedGame Game(DateTime at, int day) => new()
    {
        Version = SavedGame.CurrentVersion,
        SavedAt = at,
        Station = new SavedStation
        {
            Day = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay() with { Number = day },
            Tired = new TirednessState { TiredSeconds = 30, WaveSeconds = 2 },
            SuitAirSeconds = 5,
        },
        Bay = new SavedBay
        {
            Ship = new SavedShip { Seed = 1, File = "", Readout = "read" },
            NextSeed = 2,
            Changes = ShipRecord.Between(Made, Ship),
            Clamped = [Made.Keel],
            Pieces = [new SavedPiece { Parts = [new PartId("loose")], Body = Body }],
            Flattened = [],
            Tanks = [],
        },
        Player = Body,
    };

    private static SavedBody Body => new()
    {
        Position = new Vector3(1.5f, -2, 3.25f),
        Rotation = Quaternion.CreateFromYawPitchRoll(0.3f, 0.2f, 0.1f),
        Linear = new Vector3(0.1f, 0, -0.4f),
        Angular = new Vector3(0, 0.7f, 0),
        Asleep = true,
    };

    private static Plane AcrossLongestSide(Part part)
    {
        var bounds = part.Shape.Bounds();
        var axes = new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ };
        var normal = axes.MaxBy(axis => Vector3.Dot(axis, bounds.Size));
        return new Plane(normal, -Vector3.Dot(normal, bounds.Center));
    }
}
