using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>Noting and forgetting pieces: only the reports of the drop points involved are built again.</summary>
public sealed class DropSurveyNoteTests
{
    private static readonly Piece[] Decks =
        [.. Enumerable.Range(0, 400).Select(index => Drops.Lump($"deck{index}", 0, 1))];

    [Fact]
    [Trait("Example", "E1")]
    public static void Note_SameBoxNewCentre_SameReportsListAndObjects() =>
        AssertUnchanged(survey => survey.Note(Drops.At(Decks[0], 4.5f)));

    [Fact]
    [Trait("Example", "E1")]
    public static void Note_IntoAnotherBox_RebuildsOnlyThoseTwoPoints()
    {
        var survey = DecksInTheAlloyBin();
        var before = survey.Reports;

        survey.Note(Drops.At(Decks[0], 12));

        Assert.Equal([0, 2, 4, 5, 6, 7], Surveys.Kept(before, survey.Reports));
        Assert.Equal(399, ((BinReport)survey.Reports[1]).Count);
        Assert.Equal(1, ((ChuteReport)survey.Reports[3]).Count);
    }

    [Fact]
    public static void Note_CentreInNoBox_ChangesNothing() =>
        AssertUnchanged(survey => survey.Note(Drops.At(Drops.Lump("stray", 5, 5), 2)));

    [Fact]
    public static void Forget_PieceNeverNoted_ChangesNothing() =>
        AssertUnchanged(survey => survey.Forget(Drops.Lump("stray", 5, 5)));

    [Fact]
    public static void Note_PieceMovedOutOfItsBox_LeavesItsReport()
    {
        var piece = Drops.Lump("deck", 0, 1);
        var survey = Surveys.Of(Drops.At(piece, 4));
        var inside = ((BinReport)survey.Reports[1]).Count;

        survey.Note(Drops.At(piece, 2));

        Assert.Equal([1, 0], [inside, ((BinReport)survey.Reports[1]).Count]);
    }

    [Fact]
    public static void Forget_PieceInABox_EmptiesItsReport()
    {
        var piece = Drops.Lump("deck", 0, 1);
        var survey = Surveys.Of(Drops.At(piece, 4));
        var before = survey.Reports;

        survey.Forget(piece);

        Assert.Equal(0, ((BinReport)survey.Reports[1]).Count);
        Assert.Equal([0, 2, 3, 4, 5, 6, 7], Surveys.Kept(before, survey.Reports));
    }

    [Fact]
    public static void Note_ChangedPiece_ReplacesTheOldOne()
    {
        var old = Drops.Lump("deck", 0, 100);
        var survey = Surveys.Of(Drops.At(old, 4));
        var before = survey.Reports;

        survey.Forget(old);
        survey.Note(Drops.At(Drops.Lump("deck", 0, 200), 4));

        Assert.Equal(200, ((BinReport)survey.Reports[1]).Mass);
        Assert.NotSame(before, survey.Reports);
    }

    private static DropSurvey DecksInTheAlloyBin() =>
        Surveys.Of(Decks.Select(piece => Drops.At(piece, 4)).ToArray());

    // The reports list is the same object, and so is each report in a copy of it taken before.
    private static void AssertUnchanged(Action<DropSurvey> change)
    {
        var survey = DecksInTheAlloyBin();
        var before = survey.Reports;
        var objects = before.ToList();

        change(survey);

        Assert.Same(before, survey.Reports);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7], Surveys.Kept(objects, survey.Reports));
    }
}
