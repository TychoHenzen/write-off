namespace WriteOff.Core.Generation;

/// <summary>Which parts of a generated ship belong to its skin, the hull laid over the plating.</summary>
public static class SkinParts
{
    /// <summary>What the id of every slab, bell and strut of the skin starts with.</summary>
    public const string Prefix = "skin-";

    /// <summary>The look of every slab of an engine bell, which the ship's art paints as dark, hot metal.</summary>
    public const string BellLook = "engine-bell";

    /// <summary>The look of a canopy's window slabs, which the ship's art paints as dark glass.</summary>
    public const string WindowLook = "bridge-window";

    /// <summary>The look of a porthole of a cabin deck, which the ship's art paints as pale glass.</summary>
    public const string PortholeLook = "porthole";

    /// <summary>Whether a slab of this look is dark or glass, so that the ring's pits and ice would hide it.</summary>
    public static bool IsDark(string look) => look is BellLook or WindowLook or PortholeLook;

    /// <summary>Whether the part named <paramref name="id"/> is a slab, a bell or a strut of the skin.</summary>
    public static bool Is(string id) => id.StartsWith(Prefix, StringComparison.Ordinal);
}
