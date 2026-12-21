using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Saves;

/// <summary>The crushed parts of a wreck as a save holds them.</summary>
public static class FlatSaves
{
    /// <summary>The flattenings still showing on the meshes <paramref name="meshOf"/> finds.</summary>
    public static IReadOnlyList<SavedFlat> Of(CrushedLook look, Func<PartId, MeshInstance3D?> meshOf) =>
        [.. look.Flattened.Where(entry => meshOf(entry.Key) is { } mesh && look.Shows(mesh))
            .OrderBy(entry => entry.Key.Value, StringComparer.Ordinal)
            .Select(entry => Saved(entry.Key, entry.Value))];

    public static void Give(CrushedLook look, IEnumerable<SavedFlat> flats)
    {
        foreach (var flat in flats)
        {
            var basis = new Basis(flat.X.ToGodot(), flat.Y.ToGodot(), flat.Z.ToGodot());
            look.Restore(flat.Part, new Transform3D(basis, flat.Origin.ToGodot()));
        }
    }

    private static SavedFlat Saved(PartId part, Transform3D flat) => new()
    {
        Part = part,
        X = flat.Basis.Column0.ToNumerics(),
        Y = flat.Basis.Column1.ToNumerics(),
        Z = flat.Basis.Column2.ToNumerics(),
        Origin = flat.Origin.ToNumerics(),
    };
}
