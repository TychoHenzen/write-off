using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class ShipRecordTests
{
    [Fact]
    [Trait("Example", "E19")]
    public static void On_TheShipAsMade_PutsBackEveryCutSliceDrainAndWear()
    {
        var worked = Worked.Ship;
        var written = SaveJson.Write(ShipRecord.Between(Worked.Made, worked));

        var restored = SaveJson.Read<ShipRecord>(written, "test").On(Worked.Made);

        Assert.Equal(Told(worked.Parts), Told(restored.Parts));
        Assert.Equal(worked.Joints, restored.Joints);
    }

    [Fact]
    public static void SaveJson_AChangedPart_RoundTripsItsConditionAndInteractionState()
    {
        var part = Worked.Made.Parts[0] with
        {
            Condition = 0.8,
            TearDamage = 0.2,
            Powered = true,
            Opened = true,
            StrippedFrom = Worked.Made.Keel,
        };

        var restored = SaveJson.Read<Part>(SaveJson.Write(part), "test");

        Assert.Equal(SaveJson.Write(part), SaveJson.Write(restored));
    }

    [Fact]
    public static void Between_AShipAsMade_RecordsNothing()
    {
        var record = ShipRecord.Between(Worked.Made, Worked.Made);

        Assert.Empty(record.Parts);
        Assert.Empty(record.RemovedParts);
        Assert.Empty(record.Joints);
        Assert.Empty(record.RemovedJoints);
    }

    [Fact]
    public static void Between_AShipWithAPartGone_RecordsOnlyTheChanges()
    {
        var made = Worked.Made;
        var gone = made.Parts.First(part => part.Id != made.Keel).Id;
        var left = new StructureGraph(
            made.Keel,
            made.Parts.Where(part => part.Id != gone),
            made.Joints.Where(joint => !joint.Holds(gone)));

        var record = ShipRecord.Between(made, left);

        Assert.Equal([gone], record.RemovedParts);
        Assert.Empty(record.Parts);
        Assert.Equal(made.JointsOf(gone).Select(joint => joint.Id), record.RemovedJoints);
    }

    private static IEnumerable<string> Told(IEnumerable<Part> parts) => parts.Select(SaveJson.Write);
}
