namespace WriteOff.Core.Generation;

/// <summary>The bow or stern wall: its id, the ring it is bolted to, and where it starts along Z.</summary>
internal readonly record struct EndWall(string Id, RingFrame Ring, float From);
