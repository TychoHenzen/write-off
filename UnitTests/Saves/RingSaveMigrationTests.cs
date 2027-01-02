using System.Numerics;
using WriteOff.Core.Ring;
using WriteOff.Core.Saves;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class RingSaveMigrationTests
{
    private static readonly RingLayout Ring = DataFile.Load<RingLayout>("ring.json");

    [Fact]
    public static void Curved_APreAnnulusSave_MigratesEachSavedWreckOnce()
    {
        var old = PreAnnulusSave();
        var migrated = RingSaveMigration.Curved(old, Ring);
        var loadedAgain = RingSaveMigration.Curved(migrated, Ring);
        var world = Storied.World(Storied.Story.WorldSeed);
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);
        var savedWrecks = Wrecks(loadedAgain);
        var marks = RingMap.Of(new RingMap.Snapshot(
            Ring,
            RingMap.Scattered(world, savedWrecks),
            log,
            savedWrecks));
        var beacon = Assert.Single(marks, mark => mark.Id == "place:beacon");

        Assert.True(migrated.Curved);
        Assert.Equal(Ring.Debris.OnBand(old.Wrecks[0].Body.Position), migrated.Wrecks[0].Body.Position);
        Assert.Equal(old.Wrecks.Select(wreck => wreck.Seed), migrated.Wrecks.Select(wreck => wreck.Seed));
        Assert.Equal(migrated, loadedAgain);
        Assert.Equal(At(migrated.Wrecks[0].Body.Position), beacon.At);
        Assert.DoesNotContain(marks, mark => mark.Id == "place:tally");
        Assert.Equal(0, marks.Count(mark => mark.Kind == MapMarkKind.Wreck));
    }

    private static SavedRing PreAnnulusSave() => new()
    {
        NextSeed = 54,
        Wrecks =
        [
            Wreck(37, new Vector3(-720, -30, 720)),
            Wreck(52, new Vector3(700, -40, -700))
        ]
    };

    private static Vector2 At(Vector3 position) => new(position.X, position.Z);

    private static IReadOnlyList<AdriftWreck> Wrecks(SavedRing saved) =>
        [.. saved.Wrecks.Select(wreck => new AdriftWreck(wreck.Seed, wreck.Body.Position))];

    private static SavedWreck Wreck(int seed, Vector3 position) => new()
    {
        Seed = seed,
        Body = new SavedBody
        {
            Position = position,
            Rotation = Quaternion.Identity,
            Linear = Vector3.Zero,
            Angular = Vector3.Zero,
            Asleep = false
        },
        Crushed = [],
        Flattened = []
    };
}
