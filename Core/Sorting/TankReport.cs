using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Sorting;

/// <summary>What the tank farm holds: each fluid the drain kit pumped into it.</summary>
public sealed record TankReport : DropReport
{
    /// <summary>What each tank holds, in fluid id order. An empty tank is left out.</summary>
    public required IReadOnlyList<FluidMass> Contents { get; init; }

    public override string Text
    {
        get
        {
            var lines = Contents.Select(entry => Wording.Invariant($"{entry.Mass:0} kg {entry.Fluid.Name}"));
            return string.Join('\n', lines.DefaultIfEmpty(Empty).Prepend(Point.Title));
        }
    }

    public override string? Vacant => Contents.Count == 0 ? Empty : null;
}
