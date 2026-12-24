using WriteOff.Core.Generation;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>One game's story: which wreck holds which fragment, with the anchor wrecks where the story leads.</summary>
/// <param name="Story">The story the world places.</param>
/// <param name="Hosts">The anchor wrecks first, then the scattered wrecks in the order they were opened.</param>
public sealed record StoryWorld(StoryTunables Story, IReadOnlyList<Host> Hosts)
{
    /// <summary>Where each wreck of the story lies.</summary>
    public IReadOnlyList<WreckSpot> Spots => [.. Hosts.Select(host => host.Spot)];

    /// <summary>The papers the ship of <paramref name="seed"/> holds for the story, none for most seeds.</summary>
    public IReadOnlyList<Document> NotesOf(int seed) =>
        [.. Hosts.Where(host => host.Spot.Seed == seed).SelectMany(host => host.Held).Select(held => held.Paper)];
}
