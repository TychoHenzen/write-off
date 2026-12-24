namespace WriteOff.Core.Generation.Hull;

/// <summary>The skin between two neighbouring rings: one slab for each edge of the outline.</summary>
/// <param name="From">The ring behind.</param>
/// <param name="To">The ring ahead.</param>
/// <param name="Slabs">The ids of the slabs, the one at <c>at</c> on the edge from corner <c>at</c> on.</param>
internal sealed record Band(Station From, Station To, IReadOnlyList<string> Slabs);
