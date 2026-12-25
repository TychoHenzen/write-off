namespace WriteOff.Core.Generation;

/// <summary>Whether the sizes in <c>Data/generator.json</c> fit inside one another.</summary>
internal static class GeneratorFit
{
    public static IEnumerable<string> Problems(GeneratorTunables tunables) =>
        Doors(tunables).Concat(Cables(tunables)).Concat(Trenches(tunables))
            .Concat(Pods(tunables)).Concat(Holds(tunables)).Concat(RoleHolds(tunables));

    // A doorway has to clear the posts at its sides and leave a lintel under the roof beam.
    private static IEnumerable<string> Doors(GeneratorTunables tunables)
    {
        var top = tunables.DeckLevel + tunables.Door.Height;
        var frame = tunables.Makers.WidestFrame;
        return tunables.Modules.Spine
            .Where(entry => entry.Value.Width - frame <= tunables.Door.Width || entry.Value.Roof - (frame / 2) <= top)
            .Select(entry => $"modules.{entry.Key} is too small for the door");
    }

    // A cable turns along its wall within the thickness of an end post.
    private static IEnumerable<string> Cables(GeneratorTunables tunables) =>
        tunables.Lines.All
            .Where(entry => entry.Value.Size >= tunables.Makers.ThinnestFrame)
            .Select(entry => $"lines.{entry.Key}.size must be below the thinnest frame size");

    private static IEnumerable<string> Trenches(GeneratorTunables tunables) =>
        tunables.Modules.All
            .Where(entry => entry.Value.Trench is { } trench && trench.To >= entry.Value.Width / 2)
            .Select(entry => $"modules.{entry.Key}.trench reaches the wall");

    // The breaker and the valve at a pod's clamp stand in the gap, the pipes under the floor feed one pod each side,
    // and a drive pod's machinery sticks out no further than the drive's, within the ship's length.
    private static IEnumerable<string> Pods(GeneratorTunables tunables)
    {
        var (gap, fittings, lines) = (tunables.Layout.PodGap, tunables.Fittings, tunables.Lines);
        if (gap <= fittings.Breaker.Size.Z || gap <= fittings.Valve.Size.X)
        {
            yield return "layout.pod_gap is too small for a breaker and a valve";
        }

        if (MathF.Sign(lines.Fuel.Offset) == MathF.Sign(lines.Coolant.Offset))
        {
            yield return "lines.fuel and lines.coolant must run on opposite sides";
        }

        if (tunables.Modules.DrivePod.SternDepth > tunables.Modules.Drive.SternDepth)
        {
            yield return "modules.drive_pod sticks out further aft than modules.drive";
        }
    }

    // A Class 2 hauler's other modules keep their own lengths, and its holds share what is left, the shortest when
    // every one of them is on the spine.
    private static IEnumerable<string> Holds(GeneratorTunables tunables)
    {
        var (modules, layout) = (tunables.Modules, tunables.Layout);
        var shares = modules.Bridge.LengthShare + modules.Quarters.LengthShare +
            modules.Reactor.LengthShare + modules.Drive.LengthShare;
        var kept = shares * layout.MetresPerShare;
        return layout.ClassTwo
            .Select((size, at) => (size.Length - kept) / size.Holds >= layout.ShortestHold
                ? null
                : $"layout.class_two[{at}].length leaves a cargo hold shorter than layout.shortest_hold")
            .OfType<string>();
    }

    // The same for the other roles: a Class 2 ship's bulk modules share the length its other modules leave.
    private static IEnumerable<string> RoleHolds(GeneratorTunables tunables) =>
        from role in tunables.Roles.Roles.Where(entry => entry.Hold is not null)
        from size in role.Sizes.Where(size => ShipStats.ClassOfLength(size.Length) == ShipClass.Two)
        where RoleHold(role, size, tunables) < tunables.Layout.ShortestHold
        select $"roles.{role.Role}: a {size.Length} m ship leaves a bulk module shorter than layout.shortest_hold";

    private static float RoleHold(RoleTunables role, BulkSize size, GeneratorTunables tunables)
    {
        var kinds = role.SpineWith(size.Holds).Select(kind => new ShipModule(kind)).ToList();
        var kept = kinds.Where(module => !module.IsBulk)
            .Sum(module => tunables.Modules.For(module.Kind).LengthShare) * tunables.Layout.MetresPerShare;
        return (size.Length - kept) / kinds.Count(module => module.IsBulk);
    }
}
