using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Sorting;

/// <summary>What the tank farm holds: each fluid the drain kit pumped into it.</summary>
public sealed record TankReport : DropReport
{
    /// <summary>What each tank holds, in fluid id order. An empty tank is left out.</summary>
    public required IReadOnlyList<FluidMass> Contents { get; init; }

    /// <summary>What every tank's fluid would sell for, in credits.</summary>
    public required double Worth { get; init; }

    public override string Text => string.Join('\n', Lines());

    public override string? Vacant => Contents.Count == 0 ? Empty : null;

    /// <summary>The report on <paramref name="contents"/>, what <paramref name="point"/> holds.</summary>
    public static TankReport Of(DropPoint point, IReadOnlyList<FluidMass> contents, PriceList prices) =>
        new TankReport { Point = point, Contents = contents, Worth = prices.FluidWorth(contents) };

    private IEnumerable<string> Lines()
    {
        yield return Point.Title;
        if (Contents.Count == 0)
        {
            yield return Empty;
            yield break;
        }

        foreach (var entry in Contents)
        {
            yield return Wording.Invariant($"{entry.Mass:0} kg {entry.Fluid.Name}");
        }

        yield return Wording.Worth(Worth);
    }
}
