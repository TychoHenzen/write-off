namespace WriteOff.Core.Survival;
/// <summary>A supply the Tender sells to the station.</summary>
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
}
