using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MeshArrays = Godot.Collections.Array;

namespace WriteOff.Game.Ring;

/// <summary>Copies packed vertex streams and offsets indices in exact source order.</summary>
internal static class WreckArrayStreams
{
    internal static Variant JoinStream(IReadOnlyList<MeshArrays> arrays, int slot) =>
        arrays[0][slot].VariantType switch
        {
            Variant.Type.PackedVector3Array => Join(arrays, slot, value => value.AsVector3Array()),
            Variant.Type.PackedVector2Array => Join(arrays, slot, value => value.AsVector2Array()),
            Variant.Type.PackedFloat32Array => Join(arrays, slot, value => value.AsFloat32Array()),
            Variant.Type.PackedColorArray => Join(arrays, slot, value => value.AsColorArray()),
            _ => default,
        };

    private static T[] Join<T>(IReadOnlyList<MeshArrays> arrays, int slot, Func<Variant, T[]> unpack)
    {
        var streams = arrays.Select(array => unpack(array[slot])).ToList();
        var result = new T[streams.Sum(stream => stream.Length)];
        var at = 0;
        foreach (var stream in streams)
        {
            stream.CopyTo(result, at);
            at += stream.Length;
        }

        return result;
    }

    internal static int[] JoinIndices(IReadOnlyList<MeshArrays> arrays, IReadOnlyList<WreckSurface> surfaces)
    {
        var streams = arrays.Select(array => array[(int)Mesh.ArrayType.Index].AsInt32Array()).ToList();
        var result = new int[streams.Sum(stream => stream.Length)];
        var at = 0;
        var offset = 0;
        for (var section = 0; section < streams.Count; section++)
        {
            foreach (var index in streams[section])
            {
                result[at++] = index + offset;
            }

            var surface = surfaces[section];
            offset += surface.Mesh.SurfaceGetArrayLen(surface.Index);
        }

        return result;
    }
}
