using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the drop points are drawn with: the translucent box that shows each catch field, which is always there, and
/// the model that stands in each kind of drop point, which comes from the assets repository and may be missing.
/// </summary>
[GlobalClass]
public partial class DropPointArt : Resource
{
    [Export]
    public Material Box { get; set; } = null!;

    /// <summary>The model of each kind of drop point that has one, by kind, such as <c>Bin</c>.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Resource> Models { get; set; } = [];

    /// <summary>The model that stands in a drop point of <paramref name="kind"/>, or null for a plain box.</summary>
    public ModelLook? Model(DropKind kind) =>
        Models.TryGetValue(kind.ToString(), out var model) ? (model as BoxModel)?.Load() : null;
}
