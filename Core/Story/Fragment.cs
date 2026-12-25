using WriteOff.Core.Generation;

namespace WriteOff.Core.Story;

/// <summary>One hand-written piece of the ring's story, and what the wreck that holds it must be like.</summary>
public sealed record Fragment
{
    /// <summary>The name other data and the player's log know the fragment by.</summary>
    public required string Id { get; init; }

    /// <summary>Whether the words are a note or a crew message, which sets their heading on a screen.</summary>
    public required DocumentKind Kind { get; init; }

    /// <summary>The words, exactly as the owner approved them.</summary>
    public required string Text { get; init; }

    public required FragmentNeeds Needs { get; init; }

    /// <summary>The id of the anchor wreck that carries this fragment, or null for one the world scatters.</summary>
    public string? Anchor { get; init; }

    /// <summary>The id of the anchor wreck whose place these words name, or null when they name none.</summary>
    public string? Place { get; init; }

    /// <summary>The paper a wreck holds for this fragment.</summary>
    public Document Paper => new(Kind, Text) { Fragment = Id };
}
