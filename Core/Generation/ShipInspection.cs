using System.Globalization;

namespace WriteOff.Core.Generation;

/// <summary>What the validation pass found on a generated ship, for the player to read.</summary>
public sealed record ShipInspection
{
    /// <summary>The id of the part the jaws hold the ship by.</summary>
    public required string ClampPoint { get; init; }

    /// <summary>How many parts joints connect to the clamp point, itself included.</summary>
    public required int PartsHeld { get; init; }

    public required int Parts { get; init; }

    /// <summary>How many rooms and airlocks have no space inside that is shut off from the outside.</summary>
    public required int RoomsReachable { get; init; }

    public required int Rooms { get; init; }

    /// <summary>What the ship's materials are worth, in credits.</summary>
    public required double Value { get; init; }

    /// <summary>The band the value rule holds the ship to.</summary>
    public required ValueTunables Band { get; init; }

    /// <summary>How many ships were thrown away and rebuilt before this one.</summary>
    public required int Rejected { get; init; }

    /// <summary>Four lines: the clamp point, the rooms, the value against its band and the rebuilds.</summary>
    public string Readout => string.Create(
        CultureInfo.InvariantCulture,
        $"""
        Clamp point: {this.ClampPoint} joins {Joined} {this.Parts} parts
        Rooms reachable: {this.RoomsReachable} of {this.Rooms}
        Value: {this.Value:N0} cr, band {this.Band.MinValue:N0}-{this.Band.MaxValue:N0} cr
        Ships rebuilt first: {this.Rejected}
        """).ReplaceLineEndings("\n");

    private string Joined => this.PartsHeld == this.Parts
        ? "all"
        : string.Create(CultureInfo.InvariantCulture, $"{this.PartsHeld} of");

    public static ShipInspection Of(GeneratedShip ship, GeneratorTunables tunables)
    {
        var definition = GeneratedShipAssembly.Define(ship, tunables);
        var rooms = RoomSpaces.Of(HullPlan.Of(ship, tunables));
        var shut = ShipValidation.SealedSpaces(definition, tunables.SuitWidth);
        return new ShipInspection
        {
            ClampPoint = definition.Keel,
            PartsHeld = ShipValidation.PartsJoinedToKeel(definition),
            Parts = definition.Parts.Count,
            RoomsReachable = rooms.Count(room => !shut.Any(room.Overlaps)),
            Rooms = rooms.Count,
            Value = tunables.Value.WorthOf(definition),
            Band = tunables.Value,
            Rejected = ship.Stats.Rejected,
        };
    }
}
