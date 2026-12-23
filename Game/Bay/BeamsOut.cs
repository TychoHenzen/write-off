using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>Hides the glow of the tractor beams while the station has no power, and shows it again.</summary>
public sealed class BeamsOut
{
    private readonly HashSet<GeometryInstance3D> _hidden = [];

    /// <summary>Hides every mesh under <paramref name="root"/> that a shader draws, which is each beam.</summary>
    public void PutOut(Node root)
    {
        var beams = root.FindChildren("*", nameof(MeshInstance3D), true, false).Cast<MeshInstance3D>()
            .Where(mesh => mesh.Mesh is not null && mesh.GetActiveMaterial(0) is ShaderMaterial);
        foreach (var beam in beams)
        {
            beam.Transparency = 1;
            _hidden.Add(beam);
        }
    }

    /// <summary>Shows every beam that <see cref="PutOut"/> hid.</summary>
    public void Relight()
    {
        foreach (var beam in _hidden.Where(GodotObject.IsInstanceValid))
        {
            beam.Transparency = 0;
        }

        _hidden.Clear();
    }
}
