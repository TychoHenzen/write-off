namespace WriteOff.Core.Generation;

/// <summary>
/// One ring of a hull's nose: how far along the nose from its base it lies and how much of the section behind it is
/// left there.
/// </summary>
/// <param name="Along">The share of the nose's length from its base to this ring, above 0 and at most 1.</param>
/// <param name="Scale">The ring's size as a share of the section at the nose's base, above 0 and below 1.</param>
public sealed record NoseRing(float Along, float Scale);
