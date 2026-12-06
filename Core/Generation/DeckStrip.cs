namespace WriteOff.Core.Generation;

/// <summary>One deck plate across a bay, from <c>Left</c> to <c>Right</c> along X.</summary>
internal readonly record struct DeckStrip(string Name, float Left, float Right);
