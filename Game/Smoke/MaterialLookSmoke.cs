using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, a part's surface shows what it is made of, so the steel hull plate
/// and the aluminium panel beside it do not look the same.
/// </summary>
public partial class MaterialLookSmoke : Node
{
    private static readonly PartId SteelPlate = new("hull-port-1");
    private static readonly PartId AluminiumPanel = new("panel-port-1a");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var steel = Surface(SteelPlate);
        var aluminium = Surface(AluminiumPanel);

        SmokeChecks.ExpectEqual(steel == aluminium, false, "whether the steel plate and aluminium panel share a surface");
        SmokeChecks.Pass(this);
    }

    private Material Surface(PartId part) =>
        PartNodes.MeshOf(Bay.Ship.Bodies.Of(part), part).Mesh.SurfaceGetMaterial(0);
}
