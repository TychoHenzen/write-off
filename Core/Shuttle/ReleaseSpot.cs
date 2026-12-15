namespace WriteOff.Core.Shuttle;

/// <summary>Where a wreck is when the tow beam lets it go, as far as the jaws are concerned.</summary>
public enum ReleaseSpot
{
    /// <summary>Outside the capture zone, so the jaws leave the wreck alone.</summary>
    Adrift,

    /// <summary>In the capture zone while the jaws hold nothing, so they take the wreck.</summary>
    JawsEmpty,

    /// <summary>In the capture zone while the jaws already hold a wreck, so they refuse a second one.</summary>
    JawsFull,
}
