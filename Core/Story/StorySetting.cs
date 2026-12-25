using WriteOff.Core.Generation;

namespace WriteOff.Core.Story;

/// <summary>What a world is placed against: the story, the generator that builds ships, and the taken seeds.</summary>
/// <param name="Story">The fragments, anchors and spots.</param>
/// <param name="Generator">The generator the wrecks are built by, so a fragment fits the ship the game builds.</param>
/// <param name="Reserved">Seeds that other wrecks of the ring or the bay already use, which no host may take.</param>
public sealed record StorySetting(StoryTunables Story, GeneratorTunables Generator, IReadOnlyList<int> Reserved);
