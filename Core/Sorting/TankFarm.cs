using WriteOff.Core.Materials;

namespace WriteOff.Core.Sorting;

/// <summary>The station's tanks, one for each fluid, which the drain kit pumps into.</summary>
public sealed class TankFarm
{
    private readonly SortedDictionary<string, double> _tanks = new(StringComparer.Ordinal);

    /// <summary>What each tank holds, in kg, in fluid id order. An empty tank is left out.</summary>
    public IReadOnlyList<FluidMass> Contents =>
        _tanks.Select(tank => new FluidMass { FluidId = tank.Key, Mass = tank.Value }).ToList();

    /// <summary>Adds each fluid to its tank.</summary>
    public void Pump(IEnumerable<FluidMass> fluids)
    {
        foreach (var entry in fluids)
        {
            _tanks[entry.FluidId] = _tanks.GetValueOrDefault(entry.FluidId) + entry.Mass;
        }
    }
}
