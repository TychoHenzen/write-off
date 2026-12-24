using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// The photo of the crew on the first bunk and the manifest on the first crate: the two found items that sit on a
/// piece of furniture instead of a screen. A player who looks at either up close finds it.
/// </summary>
internal static class Keepsakes
{
    private const string Bunk = "bunk";
    private const string Crate = "crate";

    // ASSUMPTION: the photo and the manifest are one line of words each, built from the nameplate alone, because no
    // story text has been written for them yet and the line must still tell two ships apart on the board.
    public static List<PartDefinition> Add(IReadOnlyList<PartDefinition> parts, ShipStats stats)
    {
        var held = parts.ToList();
        Keep(held, Bunk, new Document(DocumentKind.Photo, $"The crew of the {stats.Nameplate} on the dock."));
        Keep(held, Crate, new Document(DocumentKind.Manifest, $"Freight of the {stats.Nameplate}, unsigned."));
        return held;
    }

    // A ship with no such furniture keeps nothing there.
    private static void Keep(List<PartDefinition> parts, string look, Document document)
    {
        var at = parts.FindIndex(part => part.Look == look);
        if (at >= 0)
        {
            parts[at] = parts[at] with { Evidence = [document.Shown] };
        }
    }
}
