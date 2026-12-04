using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The model that stands in each drop point whose kind has one, such as a skip in each bin. Each grows evenly until it
/// meets the drop point's box and rests on the box's floor, in the bay's frame. A drop point whose model is missing
/// keeps only its translucent box.
/// </summary>
public partial class DropPointModels : Node3D
{
    /// <summary>The model of each kind of drop point that has one, by kind, such as <c>Bin</c>.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Resource> Models { get; set; } = [];

    // ASSUMPTION: this node reads the sorting file itself, as the bay does, so the drop points' art stays apart from
    // the code that runs their fields and reports.
    public override void _Ready()
    {
        foreach (var point in DataFiles.Load<SortingRules>("sorting.json").DropPoints)
        {
            if (Look(point.Kind) is { } model)
            {
                AddChild(Placed(point, model));
            }
        }
    }

    private ModelLook? Look(DropKind kind) =>
        Models.TryGetValue(kind.ToString(), out var model) ? (model as BoxModel)?.Load() : null;

    private static MeshInstance3D Placed(DropPoint point, ModelLook model) => new()
    {
        Name = $"{point.Id}_model",
        Mesh = model.Mesh,
        MaterialOverride = model.Skin,
        Transform = ModelFit.Upright(model.Mesh.GetAabb().ToNumerics(), point.Box).ToGodot(),
    };
}
