namespace WriteOff.Core.Story;

/// <summary>A string the player drew between two pins. It claims nothing: the game never marks a link right.</summary>
public readonly record struct PinString(PinId From, PinId To)
{
    /// <summary>Whether the string joins these two pins, whichever way round it was drawn.</summary>
    public bool Joins(PinId a, PinId b) => (From == a && To == b) || (From == b && To == a);
}
