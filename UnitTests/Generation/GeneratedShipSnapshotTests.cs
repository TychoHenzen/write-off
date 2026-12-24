using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// Compares seed 1234 with the ship committed in <c>Snapshots/seed-1234.json</c>, so a ship that comes out the same on
/// this run as on the run that wrote the file is the same across separate runs. A change to the generator or its
/// tunables that meant to change the ship replaces that file with the new ship, in the same shape.
/// </summary>
public sealed class GeneratedShipSnapshotTests
{
    private const int Seed = 1234;

    private static readonly ShipSnapshot Snapshot = ShipSnapshot.Load("seed-1234.json");
    private static readonly ShipDefinition Made = Hauled.Definition(Seed);

    public static TheoryData<string> PartIds => new(Snapshot.Ship.Parts.Select(part => part.Id));

    [Fact]
    public static void Generate_Seed1234_GivesTheSnapshotsStats() =>
        Assert.Equal(Snapshot.Stats, Hauled.Ship(Seed).Stats);

    [Fact]
    public static void Define_Seed1234_GivesTheSnapshotsNameAndKeel()
    {
        Assert.Equal(Snapshot.Ship.Name, Made.Name);
        Assert.Equal(Snapshot.Ship.Keel, Made.Keel);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_Seed1234_GivesTheSnapshotsPartsInTheirOrder() =>
        Assert.Equal(Snapshot.Ship.Parts.Select(part => part.Id), Made.Parts.Select(part => part.Id));

    [Theory]
    [MemberData(nameof(PartIds))]
    [Trait("Example", "E4")]
    [Trait("Example", "E5")]
    public static void Define_Seed1234_GivesEachSnapshotPartItsFields(string id)
    {
        var expected = Snapshot.Ship.Parts.Single(part => part.Id == id);

        var part = Made.Parts.Single(candidate => candidate.Id == id);

        Assert.Equal(expected.Kind, part.Kind);
        Assert.Equal(expected.Center, part.Center);
        Assert.Equal(expected.Size, part.Size);
        Assert.Equal(expected.Materials, part.Materials);
        Assert.Equal(expected.Condition, part.Condition);
        Assert.Equal(expected.Fluids, part.Fluids);
        Assert.Equal(expected.Look, part.Look);
        Assert.Equal(expected.Marks, part.Marks);
        Assert.Equal(expected.Signs, part.Signs);
        Assert.Equal(expected.Registry, part.Registry);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_Seed1234_GivesTheSnapshotsRooms() => Assert.Equal(Snapshot.Ship.Indoors, Made.Indoors);

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_Seed1234_GivesTheSnapshotsJointsInTheirOrder() =>
        Assert.Equal(Snapshot.Ship.Joints, Made.Joints);
}
