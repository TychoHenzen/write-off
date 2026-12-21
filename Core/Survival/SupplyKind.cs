namespace WriteOff.Core.Survival;

/// <summary>A need of the station, which the Tender sells supplies for.</summary>
public enum SupplyKind
{
    /// <summary>Food, counted in kilocalories.</summary>
    Food,

    /// <summary>Water, counted in litres.</summary>
    Water,

    /// <summary>Oxygen, counted in kilograms.</summary>
    Oxygen,

    /// <summary>The shuttle's fuel, counted in kilograms of reaction mass.</summary>
    Fuel,

    /// <summary>The station's power, counted in kilowatt hours of fuel cells.</summary>
    Power,

    /// <summary>Suit and tool stock: scrubber cartridges, suit batteries and cutter tips, counted in kits.</summary>
    SuitStock,

    /// <summary>Medical supplies, counted in treatments.</summary>
    Medical,
}
