namespace WriteOff.Core.Generation;

/// <summary>A turn from a cable's wall to a doorway: its name, the ring beside it and where it starts in Z.</summary>
internal readonly record struct CableTurn(string Name, RingFrame Ring, float From);
