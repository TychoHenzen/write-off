using System.Linq;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>
/// A model that stands for a box in the bay, such as a ship's part or a drop point. Both files live in the assets
/// repository and are named by path, so the bay still loads, with plain boxes, when that repository is missing.
/// </summary>
[GlobalClass]
public partial class BoxModel : Resource
{
    /// <summary>The model's mesh, such as an OBJ file under <c>res://Assets/Models/</c>.</summary>
    [Export(PropertyHint.File, "*.obj")]
    public string MeshPath { get; set; } = "";

    /// <summary>The material the model wears, or empty to wear the material of what it stands for.</summary>
    [Export(PropertyHint.File, "*.tres")]
    public string SkinPath { get; set; } = "";

    /// <summary>
    /// Whether the model shows a front along its own +Z axis, such as a locker's doors, which turns to face into the
    /// room when the part stands to one side of the ship's middle line.
    /// </summary>
    [Export]
    public bool FacesRoom { get; set; }

    /// <summary>
    /// Whether the model shows a front along its own +Z axis that turns to face the ship's bow, such as a chair that
    /// faces the console ahead of it or a terminal whose screen faces fore.
    /// </summary>
    [Export]
    public bool FacesFore { get; set; }

    /// <summary>
    /// Models of the same thing at other proportions. The part is drawn as whichever of these and this model fills its
    /// box the most, so a tall crate is not a short one stretched. They are typed as resources, because an array typed
    /// as this script would keep the script loaded when the game exits.
    /// </summary>
    [Export]
    public Godot.Collections.Array<Resource> Alternates { get; set; } = [];

    /// <summary>The model as loaded with its alternates, or null when its mesh is missing.</summary>
    public ModelLook? Load() => ArtFiles.Load<Mesh>(MeshPath) is { } mesh
        ? new ModelLook(mesh, ArtFiles.Load<Material>(SkinPath))
        {
            FacesRoom = FacesRoom,
            FacesFore = FacesFore,
            Alternates = [.. Alternates.OfType<BoxModel>().Select(model => model.Load()).OfType<ModelLook>()],
        }
        : null;
}
