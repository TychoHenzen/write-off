using WriteOff.Core.Ring;

namespace WriteOff.Core.Saves;

/// <summary>Moves pre-annulus saved wreck positions into the curved ring once, without restoring removed wrecks.</summary>
public static class RingSaveMigration
{
    /// <summary>The saved ring in curved coordinates, preserving exactly the wrecks present in the save.</summary>
    public static SavedRing Curved(
        SavedRing saved,
        RingLayout layout) =>
        saved.Curved ? saved : Migrate(saved, layout);

    private static SavedRing Migrate(SavedRing saved, RingLayout layout) => saved with
    {
        Curved = true,
        Wrecks =
        [
            .. saved.Wrecks.Select(wreck => wreck with
            {
                Body = wreck.Body with { Position = layout.Debris.OnBand(wreck.Body.Position) }
            })
        ]
    };
}
