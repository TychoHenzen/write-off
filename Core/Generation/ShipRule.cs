namespace WriteOff.Core.Generation;

/// <summary>A rule that every ship in the bay must keep.</summary>
internal enum ShipRule
{
    /// <summary>Some part holds every other part through joints, so the jaws can hold the whole ship by it.</summary>
    Clamp,

    /// <summary>Every room can be reached, by a door or by cutting through plates.</summary>
    Reach,

    /// <summary>The ship's value lies inside the band the economy absorbs.</summary>
    Value,
}
