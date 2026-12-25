using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>One thing of a room's kit, and the box it stands in.</summary>
internal readonly record struct Standing(Fixture Fixture, Box Box);
