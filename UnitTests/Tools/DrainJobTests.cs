using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The test drain kit takes 1 s to hook up, then pumps 50 kg a second.</summary>
public sealed class DrainJobTests
{
    private static readonly DrainTunables Kit = ToolNumbers.Set.DrainKit;

    [Fact]
    public static void For_PartWithNoFluid_Null() =>
        Assert.Null(DrainJob.For(Tanks.Ship.Part(new PartId("plate")), Kit));

    [Fact]
    public static void For_FullTank_HookupThenTheFluidOverTheRate() =>
        Assert.Equal(new DrainJob(Tanks.TankId, 1 + (420f / 50)), DrainJob.For(Tanks.Ship.Part(Tanks.TankId), Kit));

    [Fact]
    public static void For_FullTank_LeavesNoSlag() =>
        Assert.Equal(0, DrainJob.For(Tanks.Ship.Part(Tanks.TankId), Kit)!.Slag);

    [Fact]
    public static void Perform_FullTank_DrainsThatPart() =>
        Assert.Equal(Tanks.TankId, new DrainJob(Tanks.TankId, 1).Perform(Tanks.Ship).Part);
}
