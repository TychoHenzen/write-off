using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The cables and pipes of the generated hauler can be followed from room to room.</summary>
public sealed class GeneratedShipLinesTests
{
    private static readonly string[] Rooms = ["bridge1", "quarters2", "cargo3", "reactor4", "drive5"];

    public static TheoryData<int, string> Lines => new()
    {
        { 1, "cable-power" }, { 1, "cable-data" }, { 1, "pipe-fuel" }, { 1, "pipe-coolant" },
        { 2, "cable-power" }, { 2, "cable-data" }, { 2, "pipe-fuel" }, { 2, "pipe-coolant" },
    };

    [Theory]
    [Trait("Example", "E4")]
    [MemberData(nameof(Lines))]
    public static void Define_Seed_JoinsEachLineIntoOneUnbrokenRunThroughEveryRoom(int seed, string look)
    {
        var ship = Hauled.Graph(seed);
        var run = ship.Parts.Where(part => part.Look == look).ToList();

        var alone = Alone(ship, run);

        Assert.Equal(run.Count, alone.ConnectedTo(alone.Keel).Count);
        Assert.All(Rooms, room => Assert.Contains(run, part => Along(part, ship.Part(new($"{room}-ring0-floor")))));
    }

    [Theory]
    [Trait("Example", "E4")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_Seed_RunsCablesAboveTheDeckAndPipesUnderTheFloorBeams(int seed)
    {
        var ship = Hauled.Definition(seed);
        var floor = ship.Parts.Single(part => part.Id == "cargo3-ring0-floor");

        var cables = ship.Parts.Where(part => part.Look.StartsWith("cable-", StringComparison.Ordinal));
        var pipes = ship.Parts.Where(part => part.Look.StartsWith("pipe-", StringComparison.Ordinal));

        Assert.All(cables, cable => Assert.True(cable.Center.Y > floor.Center.Y + (floor.Size.Y / 2)));
        Assert.All(pipes, pipe => Assert.True(pipe.Center.Y < floor.Center.Y - (floor.Size.Y / 2)));
    }

    [Theory]
    [Trait("Example", "E4")]
    [InlineData(1, "power-cable-reactor4", "fuel-pipe-reactor4")]
    [InlineData(2, "power-turn-in-quarters2", "fuel-pipe-bridge1 fuel-pipe-quarters2")]
    public static void Define_Seed_FitsTheFirstBreakerToThePowerCableAndTheFirstValveToTheFuelPipe(
        int seed, string cable, string pipes)
    {
        var ship = Hauled.Graph(seed);

        var breaker = Others(ship, "breaker1");
        var valve = Others(ship, "valve2");

        Assert.Contains(cable, breaker);
        Assert.Equal(pipes.Split(' '), valve);
    }

    // The parts of one run and the joints among them alone, as a graph of their own.
    private static StructureGraph Alone(StructureGraph ship, IReadOnlyList<Part> run)
    {
        var ids = run.Select(part => part.Id).ToHashSet();
        var joints = ship.Joints.Where(joint => ids.Contains(joint.A) && ids.Contains(joint.B));
        return new StructureGraph(run[0].Id, run, joints);
    }

    private static bool Along(Part part, Part ring)
    {
        var (span, at) = (part.Shape.Bounds(), ring.Shape.Bounds().Center.Z);
        return MathF.Abs(span.Center.Z - at) <= span.Size.Z / 2;
    }

    private static IReadOnlyList<string> Others(StructureGraph ship, string part) => ship.JointsOf(new(part))
        .Select(joint => joint.Other(new(part)).Value)
        .Distinct()
        .Order(StringComparer.Ordinal)
        .ToList();
}
