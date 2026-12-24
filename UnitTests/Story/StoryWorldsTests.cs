using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryWorldsTests
{
    [Fact]
    [Trait("Example", "E8")]
    public static void Of_EveryWorldFromOneTo200_NoPodFragmentSitsInAWreckWithAllItsPodsDocked()
    {
        var podFragments = Storied.Story.Fragments.Where(fragment => fragment.Text.Contains("pods")).ToList();
        Assert.NotEmpty(podFragments);

        var contradicted = Storied.Worlds
            .SelectMany((world, at) => world.Hosts
                .Where(host => host.Held.Any(held => podFragments.Contains(held)) && !host.Ship.Escape.AnyLaunched)
                .Select(host => $"world {at + 1}: wreck {host.Spot.Seed}"))
            .ToList();

        Assert.Empty(contradicted);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Of_EveryWorldFromOneTo200_EachFragmentFitsTheShipOfItsWreck()
    {
        var misfits = Storied.Worlds
            .SelectMany(world => world.Hosts
                .SelectMany(host => host.Held.Where(held => !held.Needs.Fits(host.Ship)).Select(held => held.Id)))
            .ToList();

        Assert.Empty(misfits);
    }

    [Fact]
    public static void Of_EveryWorldFromOneTo200_HoldsEachFragmentOnce()
    {
        var every = Storied.Story.Fragments.Select(fragment => fragment.Id).Order().ToList();

        Assert.All(Storied.Worlds, world =>
            Assert.Equal(every, world.Hosts.SelectMany(host => host.Held).Select(held => held.Id).Order()));
    }

    [Fact]
    public static void Of_EveryWorldFromOneTo200_NoScatteredWreckHoldsMoreThanTheStoryAllows()
    {
        var scattered = Storied.Worlds.SelectMany(world => world.Hosts.Where(host => host.Anchor is null));

        Assert.All(scattered, host => Assert.InRange(host.Held.Count, 1, Storied.Story.PerWreck));
    }

    [Fact]
    public static void Of_EveryWorldFromOneTo200_NoWreckSharesASeedWithAnother()
    {
        Assert.All(Storied.Worlds, world =>
        {
            var seeds = world.Spots.Select(spot => spot.Seed).Concat(Storied.Reserved).ToList();

            Assert.Equal(seeds.Count, seeds.Distinct().Count());
        });
    }
}
