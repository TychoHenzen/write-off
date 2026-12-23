using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Puts out what shines without a light: glowing and unshaded surfaces turn into lit ones, and the signs take the
/// light of the bay. Materials are shared by many meshes, so each one comes back as it was.
/// </summary>
public sealed class Blackout
{
    // The scanner visor's own layers are the suit's instruments, which the station's power does not feed.
    private static readonly uint Instruments =
        RenderLayers.Only(RenderLayers.MaterialOverlay) | RenderLayers.Only(RenderLayers.StructureOverlay);

    private readonly Dictionary<StandardMaterial3D, Shine> _materials = [];
    private readonly Dictionary<Label3D, bool> _signs = [];

    /// <summary>Puts out every surface and sign under each of <paramref name="roots"/>.</summary>
    public void PutOut(IEnumerable<Node> roots)
    {
        foreach (var node in roots.SelectMany(root => root.FindChildren("*", "", true, false)))
        {
            Dim(node);
        }
    }

    /// <summary>Gives every surface and sign its glow back.</summary>
    public void Relight()
    {
        foreach (var (material, shine) in _materials)
        {
            material.EmissionEnabled = shine.Emission;
            material.ShadingMode = shine.Shading;
        }

        foreach (var (sign, shaded) in _signs.Where(entry => GodotObject.IsInstanceValid(entry.Key)))
        {
            sign.Shaded = shaded;
        }

        _materials.Clear();
        _signs.Clear();
    }

    private void Dim(Node node)
    {
        switch (node)
        {
            case Label3D sign:
                _signs.TryAdd(sign, sign.Shaded);
                sign.Shaded = true;
                break;
            case MeshInstance3D mesh when mesh.Mesh is not null && (mesh.Layers & Instruments) == 0:
                DimSurfaces(mesh);
                break;
        }
    }

    private void DimSurfaces(MeshInstance3D mesh)
    {
        for (var surface = 0; surface < mesh.Mesh.GetSurfaceCount(); surface++)
        {
            if (mesh.GetActiveMaterial(surface) is StandardMaterial3D material)
            {
                DimMaterial(material);
            }
        }
    }

    private void DimMaterial(StandardMaterial3D material)
    {
        var shines = material.EmissionEnabled || material.ShadingMode == BaseMaterial3D.ShadingModeEnum.Unshaded;
        if (!shines || !_materials.TryAdd(material, new Shine(material.EmissionEnabled, material.ShadingMode)))
        {
            return;
        }

        material.EmissionEnabled = false;
        material.ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel;
    }

    private readonly record struct Shine(bool Emission, BaseMaterial3D.ShadingModeEnum Shading);
}
