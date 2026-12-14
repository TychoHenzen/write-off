using WriteOff.Core.Shuttle;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>What the release control does for each place a wreck can be let go.</summary>
public sealed class TowBeamReleaseTests
{
    // Design decision 6: the jaws hold one wreck at a time, so the release is refused and the pilot keeps the wreck.
    [Fact]
    [Trait("Example", "E10")]
    public static void Release_InTheCaptureZoneWithFullJaws_IsRefusedAndTheBeamStaysLocked()
    {
        var step = TowBeam.Release(TowState.Locked, ReleaseSpot.JawsFull);

        Assert.Equal(TowState.Locked, step.State);
        Assert.False(step.Docked);
        Assert.Equal("The jaws are full", step.Notice);
    }

    [Fact]
    public static void Release_OutsideTheCaptureZone_LetsTheWreckGoAdrift()
    {
        var step = TowBeam.Release(TowState.Locked, ReleaseSpot.Adrift);

        Assert.Equal(TowState.Free, step.State);
        Assert.False(step.Docked);
        Assert.Equal("Beam released", step.Notice);
    }

    [Theory]
    [InlineData(ReleaseSpot.JawsEmpty)]
    [InlineData(ReleaseSpot.JawsFull)]
    public static void Release_FreeInTheCaptureZone_SaysTheBeamIsNotLocked(ReleaseSpot spot)
    {
        var step = TowBeam.Release(TowState.Free, spot);

        Assert.Equal(TowState.Free, step.State);
        Assert.False(step.Docked);
        Assert.Equal("The beam is not locked", step.Notice);
    }
}
