namespace WriteOff.Core.Generation;

/// <summary>How long each module along a ship's spine is, and the number each room's id carries.</summary>
internal static class SpineMeasures
{
    // Rooms are numbered by kind, so a room's id stays the same however many holds a ship has: the bridge is 1, the
    // quarters 2, the first hold 3, the reactor 4 and the drive 5, and each further hold takes the next number.
    private const int Kinds = 5;

    /// <summary>
    /// The length of each module, front to back. A Class 2 hauler's modules other than its cargo holds keep their own
    /// lengths and the holds share what is left, so a longer hauler has more hold. A Class 1 hauler is too short for
    /// that, so all its modules share its length.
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
        var kept = ship.Modules.Select((module, at) => IsHold(module) ? 0 : shares[at] * metres).ToList();
        var hold = (ship.Stats.Length - kept.Sum()) / ship.Modules.Count(IsHold);
        return [.. ship.Modules.Select((module, at) => IsHold(module) ? hold : kept[at])];
    }

    public static IReadOnlyList<int> Numbers(IReadOnlyList<ShipModule> modules)
    {
        var holds = 0;
        return
        [
            .. modules.Select(module => module.Kind switch
            {
                ModuleKind.Bridge => 1,
                ModuleKind.Quarters => 2,
                ModuleKind.Cargo => ++holds == 1 ? 3 : Kinds + holds - 1,
                ModuleKind.Reactor => 4,
                _ => Kinds,
            }),
        ];
    }

    private static bool IsHold(ShipModule module) => module.Kind == ModuleKind.Cargo;
}
