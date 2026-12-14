using WriteOff.Core.Readouts;

namespace WriteOff.Core.Scanning;

/// <summary>How a scan writes a reading: its label, its unit and how many of the value's units make one.</summary>
internal readonly record struct ScanLine(string Label, string Unit, double Per = 1)
{
    /// <summary>The reading in words, such as "mass 1,400 t, give or take 200 t".</summary>
    public string Of(Estimate estimate) => Wording.Invariant(
        $"{Label} {estimate.Reading / Per:N0}{Unit}, give or take {estimate.GiveOrTake / Per:N0}{Unit}");
}
