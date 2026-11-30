using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>
/// A sorted material stream, such as <c>light_alloy</c>, named the way the data files write it. The streams the game
/// knows, one bin each, are listed in <c>Data/sorting.json</c>.
/// </summary>
public readonly record struct Material(string Id)
{
    /// <summary>What a material id in a data file must look like.</summary>
    public static IdRule Ids { get; } = new IdRule("material", "ferrous");

    /// <summary>The stream in lower case words, for the interface: <c>light_alloy</c> is light alloy.</summary>
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public string Name => this.Id.Replace('_', ' ');

    public override string ToString() => this.Id;
}
