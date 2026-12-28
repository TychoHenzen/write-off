namespace WriteOff.Core.Sorting;

/// <summary>One of the two buyers of reactor cores in the hazmat channel.</summary>
public enum HazmatBuyer
{
    /// <summary>The licensed handler, which pays a bounty.</summary>
    LicensedHandler,

    /// <summary>The broker, which pays the higher offer.</summary>
    Broker,
}
