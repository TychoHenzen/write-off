namespace WriteOff.Core.Generation;

/// <summary>Which parts of a generated ship belong to its skin, the hull laid over the plating.</summary>
public static class SkinParts
{
    /// <summary>What the id of every slab, bell and strut of the skin starts with.</summary>
    public const string Prefix = "skin-";

    /// <summary>Whether the part named <paramref name="id"/> is a slab, a bell or a strut of the skin.</summary>
    public static bool Is(string id) => id.StartsWith(Prefix, StringComparison.Ordinal);
}
