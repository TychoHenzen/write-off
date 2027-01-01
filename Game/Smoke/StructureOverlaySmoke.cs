using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the hauler stands in the bay as one clamped body with every part, a marker sits on every joint,
/// and the overlay key shows the markers and hides them again.
/// </summary>
public partial class StructureOverlaySmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var graph = Bay.Ship.Graph;
        var shapes = Bay.Ship.GetNode<StaticBody3D>("Clamped").GetChildren().OfType<CollisionShape3D>().Count();
        SmokeChecks.ExpectEqual(shapes, graph.Parts.Count, "the clamped body's collision shapes");
        var markers = tree.GetNodesInGroup(StructureOverlay.MarkerGroup).Count;
        SmokeChecks.ExpectEqual(markers, graph.Joints.Count, "the joint markers");

        var camera = GetViewport().GetCamera3D();
        SmokeChecks.ExpectEqual(Shown(camera), false, "the overlay's visibility before the key");
        await SmokeChecks.Tap(tree, UiActions.ToggleStructureOverlay);
        SmokeChecks.ExpectEqual(Shown(camera), true, "the overlay's visibility after one press");
        await SmokeChecks.Tap(tree, UiActions.ToggleStructureOverlay);
        SmokeChecks.ExpectEqual(Shown(camera), false, "the overlay's visibility after a second press");
        await SmokeChecks.Tap(tree, UiActions.ToggleStructureOverlay);
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "structure overlay owns input");
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Shown(camera), false, "Escape hides the structure overlay");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "structure Escape restores gameplay");
        SmokeChecks.Pass(this);
    }

    private static bool Shown(Camera3D camera) => camera.GetCullMaskValue(RenderLayers.StructureOverlay);
}
