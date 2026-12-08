using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Preview;

/// <summary>
/// One seed's card in the batch preview: a picture of its ship, drawn once in a world of its own, over the words that
/// describe it. A card that is given no ship shows the words alone. The scene sets the card's size, the picture's light
/// and the angle it is taken from.
/// </summary>
public partial class BatchCard : Button
{
    [Export]
    public SubViewport Picture { get; set; } = null!;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    /// <summary>Shows the ship of <paramref name="graph"/>, each part drawn as <paramref name="looks"/> says.</summary>
    public void Portray(StructureGraph graph, PartLooks looks)
    {
        var parts = graph.Parts
            .Select(part => new MeshInstance3D { Mesh = PartNodes.MeshFor(part, looks.For(part)) })
            .ToList();
        parts.ForEach(part => Picture.AddChild(part));
        Frame(parts.Select(part => part.GetAabb()).Aggregate((all, one) => all.Merge(one)));
        Picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        Icon = Picture.GetTexture();
    }

    // The camera keeps its width, so a view as wide as the ship's longest side holds it from bow to stern.
    private void Frame(Aabb ship)
    {
        Camera.Size = ship.GetLongestAxisSize();
        Camera.Position = ship.GetCenter() + (Camera.Basis.Z * ship.Size.Length());
    }
}
