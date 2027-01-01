using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The suit's scanner visor. Its overlay keys show or hide an overlay's layer in the camera. The material overlay
/// takes the place of the hull: each part's painted twin shows while the part itself is hidden.
/// </summary>
public partial class ScannerVisor : Node
{
    [Export]
    public Camera3D Camera { get; set; } = null!;

    public override void _Ready()
    {
        Camera.SetCullMaskValue(RenderLayers.StructureOverlay, false);
        Camera.SetCullMaskValue(RenderLayers.MaterialOverlay, false);
        Camera.SetCullMaskValue(RenderLayers.Hull, true);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ReleaseMouse) && CloseInspection())
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed(UiActions.ToggleStructureOverlay))
        {
            FlipOwned(RenderLayers.StructureOverlay, nameof(RenderLayers.StructureOverlay));
        }

        if (@event.IsActionPressed(UiActions.ToggleMaterialOverlay))
        {
            FlipOwned(RenderLayers.MaterialOverlay, nameof(RenderLayers.MaterialOverlay));
            Flip(RenderLayers.Hull);
        }
    }

    private bool CloseInspection()
    {
        var structure = CloseOwned(RenderLayers.StructureOverlay, nameof(RenderLayers.StructureOverlay));
        var material = CloseOwned(RenderLayers.MaterialOverlay, nameof(RenderLayers.MaterialOverlay));
        if (material)
        {
            Camera.SetCullMaskValue(RenderLayers.Hull, true);
        }

        return structure || material;
    }

    private bool CloseOwned(int layer, string owner)
    {
        if (!Camera.GetCullMaskValue(layer))
        {
            return false;
        }

        FlipOwned(layer, owner);
        return true;
    }

    private void Flip(int layer) => Camera.SetCullMaskValue(layer, !Camera.GetCullMaskValue(layer));

    private void FlipOwned(int layer, string owner)
    {
        var visible = !Camera.GetCullMaskValue(layer);
        Flip(layer);
        if (visible)
        {
            InputOwnership.Open(owner);
            return;
        }

        InputOwnership.Close(owner);
    }
}
