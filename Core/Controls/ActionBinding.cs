namespace WriteOff.Core.Controls;

/// <summary>One input action: the name the game reads, its help text, and the keys bound to it.</summary>
public sealed record ActionBinding
{
    /// <summary>The action name the game code reads, such as <c>thrust_forward</c>.</summary>
    public required string Action { get; init; }

    /// <summary>What the action does, shown in the help overlay.</summary>
    public required string Label { get; init; }

    /// <summary>Key names as the engine spells them, such as <c>W</c> or <c>Space</c>, or <c>MouseLeft</c>.</summary>
    public required IReadOnlyList<string> Keys { get; init; }

    internal IEnumerable<string> Problems()
    {
        if (string.IsNullOrWhiteSpace(Label))
        {
            yield return $"{Action} has no label";
        }

        if (Keys is null || Keys.Count == 0)
        {
            yield return $"{Action} has no keys";
        }
    }
}
