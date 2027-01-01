using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: every part has a painted twin in the colour sorting.json gives its main material, the overlay
/// key swaps the hull for the twins and back, and a part severed into a piece of its own takes its twin along.
/// </summary>
public partial class MaterialOverlaySmoke : Node
{
    private const string Hull = "hull True, overlay False";

    private static readonly PartId Panel = new("panel-port-1a");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var overlay = new MaterialOverlay(DataFiles.Load<SortingRules>("sorting.json").Catalog);
        var wrong = Bay.Ship.Graph.Parts.Where(part => Paint(part.Id) != Expected(overlay, part)).ToList();
        SmokeChecks.ExpectEqual(wrong.Count, 0, $"the parts painted wrong, such as {wrong.FirstOrDefault()?.Id}");
        SmokeChecks.ExpectEqual(Paint(Panel), new Color("#4fa3e0"), "the light alloy panel's paint");

        var camera = GetViewport().GetCamera3D();
        SmokeChecks.ExpectEqual(Shown(camera), Hull, "what the camera shows before the key");
        await SmokeChecks.Tap(tree, UiActions.ToggleMaterialOverlay);
        SmokeChecks.ExpectEqual(Shown(camera), "hull False, overlay True", "what the camera shows after one press");
        await SmokeChecks.Tap(tree, UiActions.ToggleMaterialOverlay);
        SmokeChecks.ExpectEqual(Shown(camera), Hull, "what the camera shows after a second press");

        await CloseBoth(tree, camera);

        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Panel));
        var body = Bay.Ship.Bodies.Of(Panel);
        var twin = PartNodes.OverlayOf(body, Panel);
        SmokeChecks.ExpectEqual(body is RigidBody3D, true, "whether the severed panel has a body of its own");
        SmokeChecks.ExpectEqual(twin.Mesh, PartNodes.MeshOf(body, Panel).Mesh, "the severed panel's twin's mesh");
        SmokeChecks.Pass(this);
    }

    private async System.Threading.Tasks.Task CloseBoth(SceneTree tree, Camera3D camera)
    {
        await SmokeChecks.Tap(tree, UiActions.ToggleMaterialOverlay);
        await SmokeChecks.Tap(tree, UiActions.ToggleStructureOverlay);
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "inspection layers own gameplay input");
        var selected = Bay.Player.Tools.Hand.Selection;
        await SmokeChecks.Tap(tree, "select_cutter");
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection, selected, "hidden tool selection is ignored");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Shown(camera), Hull, "Escape restores the hull");
        SmokeChecks.ExpectEqual(camera.GetCullMaskValue(RenderLayers.StructureOverlay), false,
            "Escape hides the joints");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "Escape returns both owners");
        SmokeChecks.ExpectEqual(Input.MouseMode, MouseLook.Held, "Escape restores the pointer");
    }

    private static Color Expected(MaterialOverlay overlay, Part part)
    {
        var colour = overlay.ColourOf(MaterialOverlay.Shows(part));
        return Color.Color8(colour.R, colour.G, colour.B);
    }

    private static string Shown(Camera3D camera)
    {
        var hull = camera.GetCullMaskValue(RenderLayers.Hull);
        var painted = camera.GetCullMaskValue(RenderLayers.MaterialOverlay);
        return $"hull {hull}, overlay {painted}";
    }

    private Color Paint(PartId part) =>
        ((StandardMaterial3D)PartNodes.OverlayOf(Bay.Ship.Bodies.Of(part), part).MaterialOverride).AlbedoColor;
}
