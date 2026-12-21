using WriteOff.Core.Sorting;

namespace WriteOff.UnitTests.Support;

/// <summary>Drop surveys over the sorting file of <see cref="Drops"/>, with pieces already noted.</summary>
internal static class Surveys
{
    /// <summary>A survey of <paramref name="loose"/>, with empty tanks and an idle bench.</summary>
    public static DropSurvey Of(params LoosePiece[] loose) =>
        Of(new TankFarm(), new StripBench(Drops.Rules), loose);

    /// <summary>A survey of <paramref name="loose"/> with the given tanks and bench.</summary>
    public static DropSurvey Of(TankFarm tanks, StripBench bench, params LoosePiece[] loose)
    {
        var survey = new DropSurvey(Drops.Rules, Pricing.List, new Stations(tanks, bench));
        foreach (var entry in loose)
        {
            survey.Note(entry);
        }

        return survey;
    }

    /// <summary>The indexes of the reports that are the same object in both lists.</summary>
    public static IReadOnlyList<int> Kept(IReadOnlyList<DropReport> before, IReadOnlyList<DropReport> after) =>
        Enumerable.Range(0, before.Count).Where(index => ReferenceEquals(before[index], after[index])).ToList();
}
