using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// What the recovery bay takes and what the Reserve office pays for it, read from <c>Data/sorting.json</c>: a crew
/// member's remains on their own, a fee for each, less for remains that took a hit or a cut, and a bonus and a rise in
/// morale for a named crew member returned with care.
/// </summary>
public sealed record RecoveryRule
{
    /// <summary>The channel of the remains that wait for the Reserve office.</summary>
    public const string Channel = "crew_remains";

    /// <summary>Who pays for the remains.</summary>
    public const string Buyer = "the Reserve office";

    /// <summary>What the Reserve office pays for remains handled with care, in credits.</summary>
    public required double FeeCredits { get; init; }

    /// <summary>
    /// The share of the fee that each rough handling takes off, from 0 up to a half: a hit takes it, and a cut takes
    /// it again, so remains that were struck and cut pay the fee less two shares.
    /// </summary>
    public required double RoughShare { get; init; }

    /// <summary>What the Reserve office adds for a named crew member returned with care, in credits.</summary>
    public required double BonusCredits { get; init; }

    /// <summary>How much returning a named crew member with care raises morale, in morale points.</summary>
    public required double Morale { get; init; }

    /// <summary>How many rough handlings the remains in <paramref name="piece"/> took: a hit, a cut, or both.</summary>
    public static int Roughness(Piece piece) =>
        piece.Parts.Count(Remains.IsStruck) + piece.Parts.Count(Remains.IsCut);

    /// <summary>The name of the crew member in <paramref name="piece"/>, or null when nothing names them.</summary>
    public static string? NameOf(Piece piece) => Remains.NameOf(piece.Parts[0]);

    /// <summary>What the Reserve office pays for <paramref name="piece"/>, bonus included, in credits.</summary>
    public double Pays(Piece piece) => Fee(piece) + Bonus(piece);

    /// <summary>The fee for <paramref name="piece"/>: the full fee less a share for each rough handling.</summary>
    public double Fee(Piece piece) => FeeCredits * (1 - (RoughShare * Roughness(piece)));

    /// <summary>The bonus for <paramref name="piece"/>, which a named crew member returned with care gets.</summary>
    public double Bonus(Piece piece) => Earns(piece) ? BonusCredits : 0;

    /// <summary>The lot of remains waiting for the Reserve office, priced at what it pays for them.</summary>
    public StockLot LotOf(Piece piece) =>
        new(Channel, null, piece.Mass, NameOf(piece) ?? piece.Name)
        {
            Offer = Pays(piece),
            Buyer = Buyer,
            Morale = Earns(piece) ? Morale : 0,
        };

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("recovery_bay.fee_credits", FeeCredits)
            .Concat(TuningChecks.Positive("recovery_bay.bonus_credits", BonusCredits))
            .Concat(TuningChecks.Positive("recovery_bay.morale", Morale))
            .Concat(RoughShare is > 0 and <= 0.5 ? [] : [$"recovery_bay.rough_share must be 0 to 0.5: {RoughShare}"]);

    private static bool Earns(Piece piece) => NameOf(piece) is not null && Roughness(piece) == 0;
}
