using System.Globalization;
using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Generation;

/// <summary>The facts that describe a generated ship.</summary>
public sealed record ShipStats
{
    /// <summary>The job the ship was built for.</summary>
    public required ShipRole Role { get; init; }

    /// <summary>The ship's length from bow to stern, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The size band the ship's length puts it in: Class 1 up to 30 m, Class 2 beyond.</summary>
    public ShipClass Class => ClassOfLength(this.Length);

    /// <summary>The company that built the ship.</summary>
    public required ShipMaker Maker { get; init; }

    /// <summary>The period the ship was built in.</summary>
    public required ShipEra Era { get; init; }

    /// <summary>What the ship's frames are made of.</summary>
    public required Material FrameMaterial { get; init; }

    /// <summary>What the ship's plates are made of.</summary>
    public required Material PlateMaterial { get; init; }

    /// <summary>How many ships were thrown away and rebuilt before this one passed the rules.</summary>
    public int Rejected { get; init; }

    /// <summary>The maker, era and length in words, such as "Halvorsen Yards, early, 55 m".</summary>
    public string Nameplate => string.Create(
        CultureInfo.InvariantCulture,
        $"{MakerName}, {EraName}, {this.Length:0} m");

    /// <summary>The nameplate behind its seed, such as "Seed 5: Halvorsen Yards, early, 55 m".</summary>
    public string TitleOfSeed(int seed) => string.Create(CultureInfo.InvariantCulture, $"Seed {seed}: {Nameplate}");

    /// <summary>The size band a ship <paramref name="length"/> metres long is in.</summary>
    internal static ShipClass ClassOfLength(float length) => length <= 30f ? ShipClass.One : ShipClass.Two;

    /// <summary>The company's name as the nameplate and the registry write it.</summary>
    internal static string NameOf(ShipMaker maker) => maker switch
    {
        ShipMaker.HalvorsenYards => "Halvorsen Yards",
        ShipMaker.MeridianKinetic => "Meridian Kinetic",
        ShipMaker.CorvaneHaulage => "Corvane Haulage",
        _ => "Sato-Brandt",
    };

    private string MakerName => NameOf(this.Maker);

    private string EraName => Wording.Words(this.Era);
}
