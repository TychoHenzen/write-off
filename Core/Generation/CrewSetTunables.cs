namespace WriteOff.Core.Generation;

/// <summary>How many crew the ships of each size class carried.</summary>
public sealed record CrewSetTunables
{
    public required CrewTunables ClassOne { get; init; }

    public required CrewTunables ClassTwo { get; init; }

    /// <summary>The most crew any ship carries.</summary>
    internal int Most => Math.Max(ClassOne.Most, ClassTwo.Most);

    internal CrewTunables For(ShipClass size) => size == ShipClass.One ? ClassOne : ClassTwo;

    internal IEnumerable<string> Problems() =>
        ClassOne.Problems("crew.class_one").Concat(ClassTwo.Problems("crew.class_two"));
}
