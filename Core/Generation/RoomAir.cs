namespace WriteOff.Core.Generation;

/// <summary>What the years left of the air in one room of a ship.</summary>
public enum RoomAir
{
    /// <summary>The room is open to space.</summary>
    Vented,

    /// <summary>The room still seals, but its air has leaked away.</summary>
    Sealed,

    /// <summary>The room still seals and still holds its air.</summary>
    Pressurised,
}
