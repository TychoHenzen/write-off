using WriteOff.Core.Field;
using WriteOff.Core.Generation;

namespace WriteOff.Core.Ring;

/// <summary>
/// The dump tug, which pushes a fresh wreck into the ring once it holds none the tow beam can take, so a day never
/// starts with nothing to bring home.
/// </summary>
public sealed class DumpTug(GeneratorTunables generator, FieldTunables field)
{
    // Far more haulers than the share too big to tow can run, so a drop is always found.
    private const int MostTried = 1000;

    /// <summary>
    /// The seed of the wreck the tug brings, the first from <paramref name="nextSeed"/> whose hauler can be towed, or
    /// null when a wreck of <paramref name="massesAdrift"/>, in kg, can still be towed home.
    /// </summary>
    // ASSUMPTION: the design says the tug comes "every so often". It comes on the dawn the ring has nothing to tow.
    public int? Visit(IEnumerable<double> massesAdrift, int nextSeed) =>
        massesAdrift.Any(mass => !field.TooBig(mass))
            ? null
            : Enumerable.Range(nextSeed, MostTried).First(Towable);

    private bool Towable(int seed) =>
        !field.TooBig(GeneratedShipAssembly.Define(ShipGenerator.Generate(seed, generator), generator).Mass());
}
