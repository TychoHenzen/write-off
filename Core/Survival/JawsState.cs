namespace WriteOff.Core.Survival;

/// <summary>Whether the jaws held a wreck at the moment of the rescue.</summary>
public enum JawsState
{
    /// <summary>The jaws were empty, so the rescue costs no wreck.</summary>
    Empty,

    /// <summary>The jaws held a wreck, which the rescue costs.</summary>
    Full,
}
