namespace WriteOff.Core.Generation;

/// <summary>How long each module along a ship's spine is, and the number each room's id carries.</summary>
internal static class SpineMeasures
{
    // Rooms are numbered by kind, so a room's id stays the same however many holds a ship has: the bridge is 1, the
    // quarters 2, the first hold 3, the reactor 4 and the drive 5, and each module after those takes the next number.
    private const int Kinds = 5;

    /// <summary>
    /// The length of each module, front to back. A Class 2 ship's modules other than its bulk modules keep their own
    /// lengths and the bulk modules share what is left, so a longer hauler has more hold. A Class 1 ship is too short
    /// for that, so all its modules share its length.
    /// </summary>
    public static IReadOnlyList<float> Lengths(GeneratedShip ship, GeneratorTunables tunables)
    {
        var shares = ship.Modules.Select(module => tunables.Modules.For(module.Kind).LengthShare).ToList();
        if (ship.Stats.Class == ShipClass.One)
        {
            var perShare = ship.Stats.Length / shares.Sum();
            return [.. shares.Select(share => share * perShare)];
        }

        var metres = tunables.Layout.MetresPerShare;
        var kept = ship.Modules.Select((module, at) => module.IsBulk ? 0 : shares[at] * metres).ToList();
        var hold = (ship.Stats.Length - kept.Sum()) / ship.Modules.Count(module => module.IsBulk);
        return [.. ship.Modules.Select((module, at) => module.IsBulk ? hold : kept[at])];
    }

    public static IReadOnlyList<int> Numbers(IReadOnlyList<ShipModule> modules)
    {
        var (seen, next, numbers) = (new HashSet<ModuleKind>(), Kinds, new List<int>());
        foreach (var module in modules)
        {
            numbers.Add(FixedNumber(module.Kind, seen.Add(module.Kind)) ?? ++next);
        }

        return numbers;
    }

    // The number a kind always takes, or null for a module that takes the next free one.
    private static int? FixedNumber(ModuleKind kind, bool first) => kind switch
    {
        ModuleKind.Bridge => 1,
        ModuleKind.Quarters => 2,
        ModuleKind.Reactor => 4,
        ModuleKind.Drive => Kinds,
        ModuleKind.Cargo when first => 3,
        _ => null,
    };
}
