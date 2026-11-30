using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The suit's scanner visor. Its overlay key shows or hides the structure overlay's layer in the camera.
/// </summary>
public partial class ScannerVisor : Node
{
    [Export]
    public Camera3D Camera { get; set; } = null!;

    public override void _Ready() => Camera.SetCullMaskValue(RenderLayers.StructureOverlay, false);

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ToggleStructureOverlay))
        {
            var shown = Camera.GetCullMaskValue(RenderLayers.StructureOverlay);
            Camera.SetCullMaskValue(RenderLayers.StructureOverlay, !shown);
        }
    }
}
