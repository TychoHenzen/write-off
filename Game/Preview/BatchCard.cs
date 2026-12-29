using System.Linq;
using Godot;
using WriteOff.Core.Generation;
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
    public void Portray(StructureGraph graph, PartLooks looks, ShipRole? role = null)
    {
        var detail = graph.Parts.Where(part => RoleDetail.Shows(part, role)).ToList();
        var shown = detail.Count == 0 ? graph.Parts.Where(ShownInCutaway) : detail;
        var parts = shown
            .Select(part => new MeshInstance3D
            {
                Name = part.Id.Value,
                Mesh = PartNodes.MeshFor(part, PreviewLook(looks.For(part))),
            })
            .ToList();
        parts.ForEach(part => Picture.AddChild(part));
        var bounds = parts.Select(part => part.GetAabb()).Aggregate((all, one) => all.Merge(one));
        Frame(bounds, detail.Count > 0 ? DetailWidth(bounds) : bounds.GetLongestAxisSize());
        Picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        Icon = Picture.GetTexture();
    }

    private static bool ShownInCutaway(Part part)
    {
        var id = part.Id.Value;
        var outerRoleCue = part.Look is "outer-tank" or SkinParts.PortholeLook;
        if (SkinParts.Is(id))
        {
            return outerRoleCue;
        }

        return !id.Contains("-roof-", System.StringComparison.Ordinal)
            && !id.Contains("-hull-starboard-", System.StringComparison.Ordinal);
    }

    private static PartLook PreviewLook(PartLook look) => look with { Leak = null };

    // The camera keeps its width, so a view as wide as the ship's longest side holds it from bow to stern.
    private void Frame(Aabb ship, float width)
    {
        Camera.Size = width;
        Camera.Position = ship.GetCenter() + (Camera.Basis.Z * ship.Size.Length());
    }

    private float DetailWidth(Aabb ship)
    {
        var axes = Camera.Basis;
        var ratio = (float)Picture.Size.X / Picture.Size.Y;
        var width = axes.X.Abs().Dot(ship.Size);
        var height = axes.Y.Abs().Dot(ship.Size);
        return Mathf.Max(width, height * ratio) * 1.12f;
    }
}
