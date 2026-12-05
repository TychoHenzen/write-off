namespace WriteOff.Core.Generation;

/// <summary>Whether the sizes in <c>Data/generator.json</c> fit inside one another.</summary>
internal static class GeneratorFit
{
    public static IEnumerable<string> Problems(GeneratorTunables tunables) =>
        Doors(tunables).Concat(Cables(tunables)).Concat(Trenches(tunables));

    // A doorway has to clear the posts at its sides and leave a lintel under the roof beam.
    private static IEnumerable<string> Doors(GeneratorTunables tunables)
    {
        var top = tunables.DeckLevel + tunables.Door.Height;
        var frame = tunables.Makers.WidestFrame;
        return tunables.Modules.All
            .Where(entry => entry.Value.Width - frame <= tunables.Door.Width || entry.Value.Roof - (frame / 2) <= top)
            .Select(entry => $"modules.{entry.Key} is too small for the door");
    }

    // A cable turns along its wall within the thickness of an end post.
    private static IEnumerable<string> Cables(GeneratorTunables tunables) =>
        tunables.Lines.All
            .Where(entry => entry.Value.Size >= tunables.Makers.ThinnestFrame)
            .Select(entry => $"lines.{entry.Key}.size must be below the thinnest frame size");

    private static IEnumerable<string> Trenches(GeneratorTunables tunables) =>
        tunables.Modules.All
            .Where(entry => entry.Value.Trench is { } trench && trench.To >= entry.Value.Width / 2)
            .Select(entry => $"modules.{entry.Key}.trench reaches the wall");
}
