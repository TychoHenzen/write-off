using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A wreck adrift in the ring: its ship's seed and where it lies, in metres from the ring's origin.</summary>
public sealed record AdriftWreck(int Seed, Vector3 At);
