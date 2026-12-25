using WriteOff.Core.Grappling;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// Tool numbers for tests, the same shape as <c>Data/tools.json</c> and <c>Data/grapple.json</c> but fixed here.
/// </summary>
internal static class ToolNumbers
{
    // Copper is priced at 4 a kg too, because the mixed pieces of the tool tests hold some.
    private static PriceList WithCopper { get; } = Pricing.List with
    {
        Materials = new Dictionary<string, double> { ["ferrous"] = 1, ["light_alloy"] = 4, ["copper"] = 4 },
    };

    /// <summary>
    /// The panel's grades of <see cref="Drops"/>, and what its parts rack and the prices of <see cref="Pricing"/> pay,
    /// with copper priced at 4 a kg too, because the mixed pieces of the tool tests hold some.
    /// </summary>
    public static PanelTerms Panel { get; } = new(Drops.Grades, new PartValues(Drops.Rules.PartsRack, WithCopper));

    public static ToolTunables Set { get; } = new()
    {
        Reach = 3,
        PickRadius = 0.5f,
        Driver = new JointSeconds { Bolt = 1.5f, Clip = 0.5f },
        Surge = 0.4,
        Cutter = new CutterTunables
        {
            Precision = new JointSeconds { Weld = 6, Bolt = 4, Clip = 3 },
            Lance = new JointSeconds { Weld = 2, Bolt = 1.5f, Clip = 1 },
            LanceSlag = 4,
            Slice = new SliceTunables { Precision = 2, Lance = 0.75f, MinArea = 0.05 },
        },
        DrainKit = new DrainTunables { Hookup = 1, Rate = 50 },
    };

    /// <summary>
    /// A grapple that moves up to 500 kg. Its spring swings at one radian a second and its damping ratio is a half, so
    /// the pull asks for one m/s^2 per metre of stretch, less one per m/s of closing speed.
    /// </summary>
    public static GrappleTunables Grapple { get; } = new()
    {
        Range = 15,
        MinLength = 1.5f,
        ReelStep = 0.5f,
        MaxPull = 400,
        MinAcceleration = 0.8f,
        Frequency = 1 / (2 * MathF.PI),
        DampingRatio = 0.5f,
        ThrowSpeed = 6,
        ThrowImpulse = 600,
        TearSeconds = 1,
        TearCondition = 0.2,
    };


    /// <summary>A tool hand whose drain kit pumps into <paramref name="tanks"/>, or a tank farm of its own.</summary>
    public static ToolHand Hand(TankFarm? tanks = null) => new(Set, Grapple, tanks ?? new TankFarm());
}
