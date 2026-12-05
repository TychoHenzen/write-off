namespace WriteOff.Core.Generation;

/// <summary>One side of a bay: <c>Sign</c> is -1 for port and 1 for starboard.</summary>
internal readonly record struct HullSide(RoomBay Bay, int Sign);
