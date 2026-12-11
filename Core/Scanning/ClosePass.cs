namespace WriteOff.Core.Scanning;

/// <summary>
/// What a close pass reads off a wreck: its material mix, how many of its rooms seal and how many hold air, and how
/// many hazards of each kind it holds, each as an estimate whose range holds the true value.
/// </summary>
public sealed record ClosePass
{
    // The long-range scan takes the first readings of a wreck, so the pass's readings start after them.
    private const int FirstReading = 5;

    // The rooms take the pass's first two readings, and the hazards the ones after them.
    private const int FirstHazard = 2;

    public required IReadOnlyList<MaterialReading> Materials { get; init; }

    public required Estimate SealedRooms { get; init; }

    public required Estimate PressurisedRooms { get; init; }

    /// <summary>
    /// One reading for every kind of hazard the scanner knows, in the order it names them, a kind the wreck lacks
    /// included, so no line of the pass says for certain which hazards the wreck holds.
    /// </summary>
    public required IReadOnlyList<HazardReading> Hazards { get; init; }

    /// <summary>The pass of <paramref name="wreck"/>.</summary>
    public static ClosePass Of(Wreck wreck, ScanTunables scanner)
    {
        var reads = scanner.ClosePass;
        var kinds = scanner.Hazards.Select(hazard => hazard.Name).Distinct().ToList();
        Estimate Read(ReadingTunables reading, double truth, int number) =>
            reading.Of(truth, scanner.Offset(wreck.Seed, FirstReading + number));
        return new ClosePass
        {
            SealedRooms = Read(reads.Rooms, wreck.SealedRooms, 0),
            PressurisedRooms = Read(reads.Rooms, wreck.PressurisedRooms, 1),
            Hazards =
            [
                .. kinds.Select((kind, number) => new HazardReading(
                    kind,
                    Read(reads.Hazards, wreck.Hazards.Count(name => name == kind), FirstHazard + number))),
            ],
            Materials =
            [
                .. wreck.Materials.Select((share, number) => new MaterialReading(
                    share.Material,
                    Read(reads.Material, share.Percent, FirstHazard + kinds.Count + number))),
            ],
        };
    }

    /// <summary>
    /// The readings in words, one to a line: the material mix first, largest reading first, then the rooms, then
    /// the hazards of each kind.
    /// </summary>
    public IReadOnlyList<string> Lines =>
    [
        "material mix:",
        .. Materials.OrderByDescending(reading => reading.Percent.Reading)
            .Select(reading => "  " + new ScanLine(reading.Material.Name, "%").Of(reading.Percent)),
        new ScanLine("sealed rooms", "").Of(SealedRooms),
        new ScanLine("pressurised rooms", "").Of(PressurisedRooms),
        "hazards:",
        .. Hazards.Select(reading => "  " + new ScanLine(reading.Name, "").Of(reading.Count)),
    ];
}
