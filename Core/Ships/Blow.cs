namespace WriteOff.Core.Ships;

/// <summary>One hit between bodies: the parts that touched and the energy the hit carried, in joules.</summary>
/// <param name="Parts">The parts in the hit. A hit against the rock has only the part that struck it.</param>
/// <param name="Energy">What <see cref="Knocking.Energy"/> gives for the hit.</param>
public sealed record Blow(IReadOnlyList<PartId> Parts, double Energy);
