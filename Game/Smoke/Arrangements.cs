using System;
using System.Linq;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Smoke;

/// <summary>How the docked ship is arranged, as a player sees it: how long it is, its holds and its pods.</summary>
public static class Arrangements
{
    public static string Of(StructureGraph ship)
    {
        var bounds = Box.Around(ship.Parts.SelectMany(part => part.Shape.Corners()));
        var rooms = ship.Parts.Where(part => part.Id.Value.EndsWith("-ring0-floor", StringComparison.Ordinal))
            .ToList();
        var holds = rooms.Count(part => part.Id.Value.StartsWith("cargo", StringComparison.Ordinal));
        var pods = rooms.Where(part => part.Id.Value.Contains("pod", StringComparison.Ordinal))
            .Select(part => $"{part.Id.Value.Split("pod")[0]} {MathF.Sign(part.Shape.Bounds().Center.X)}")
            .Order(StringComparer.Ordinal);
        return $"{bounds.Size.Z:0} m, {holds} holds, pods [{string.Join(", ", pods)}]";
    }
}
