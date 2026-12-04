using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// Lays a tractor beam's mesh, one metre long along Y and centred on its origin, along a line. The beam's shader reads
/// the line's length from the instance parameter, so its bands of light keep their spacing on any beam.
/// </summary>
public static class BeamLines
{
    private static readonly StringName Length = "beam_length";

    /// <summary>The turn that points the Y axis along <paramref name="line"/>.</summary>
    public static Basis Along(Vector3 line) => new(new Quaternion(Vector3.Up, line.Normalized()));

    /// <summary>
    /// Runs <paramref name="beam"/> from <paramref name="from"/> to <paramref name="to"/>, both in its parent's frame.
    /// </summary>
    public static void Run(GeometryInstance3D beam, Vector3 from, Vector3 to)
    {
        var line = to - from;
        var stretch = Basis.FromScale(new Vector3(1, line.Length(), 1));
        beam.Transform = new Transform3D(Along(line) * stretch, from + (line / 2));
        beam.SetInstanceShaderParameter(Length, line.Length());
    }
}
