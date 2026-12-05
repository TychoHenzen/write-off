namespace WriteOff.Core.Generation;

/// <summary>What a cable or pipe of a ship carries.</summary>
public enum NetworkKind
{
    /// <summary>The pipes that move fuel.</summary>
    Fuel,

    /// <summary>The cables that carry electricity.</summary>
    Power,

    /// <summary>The cables that carry signals between the ship's systems.</summary>
    Data,

    /// <summary>The pipes that carry heat away.</summary>
    Coolant,
}
