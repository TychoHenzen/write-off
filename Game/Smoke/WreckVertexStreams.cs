using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>Reads all supported static vertex attributes in actual indexed-triangle order.</summary>
internal sealed class WreckVertexStreams
{
    private readonly Vector3[] _vertices;
    private readonly Vector3[] _normals;
    private readonly float[] _tangents;
    private readonly Color[] _colors;
    private readonly Vector2[] _uv;
    private readonly Vector2[] _uv2;
    private readonly IEnumerable<int> _indices;

    internal WreckVertexStreams(Godot.Collections.Array arrays)
    {
        CheckStatic(arrays);
        _vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        _normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        _tangents = arrays[(int)Mesh.ArrayType.Tangent].AsFloat32Array();
        _colors = arrays[(int)Mesh.ArrayType.Color].AsColorArray();
        _uv = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
        _uv2 = arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
        var index = arrays[(int)Mesh.ArrayType.Index];
        _indices = index.VariantType == Variant.Type.Nil ? Enumerable.Range(0, _vertices.Length) : index.AsInt32Array();
    }

    private static void CheckStatic(Godot.Collections.Array arrays)
    {
        // Do not claim parity of unsupported vertex attributes in any future custom/skinned art.
        for (var slot = (int)Mesh.ArrayType.Custom0; slot <= (int)Mesh.ArrayType.Weights; slot++)
        {
            SmokeChecks.ExpectEqual(arrays[slot].VariantType, Variant.Type.Nil,
                "an unsupported custom/skinning attribute");
        }
    }

    internal IEnumerable<WreckVertex> Triangles() => _indices.Select(Read);

    private WreckVertex Read(int at) => new(_vertices[at], At(_normals, at), Tangent(at),
        At(_colors, at), At(_uv, at), At(_uv2, at));

    private Vector4? Tangent(int at)
    {
        var t = at * 4;
        return _tangents.Length == 0 ? null
            : new Vector4(_tangents[t], _tangents[t + 1], _tangents[t + 2], _tangents[t + 3]);
    }

    private static T? At<T>(T[] data, int index) where T : struct => data.Length == 0 ? null : data[index];
}
