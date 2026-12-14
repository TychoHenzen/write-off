using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Shuttle;

/// <summary>The tractor beam as the pilot sees it: a line of light from the emitter to the wreck in tow.</summary>
public partial class TowLine : MeshInstance3D
{
    /// <summary>Where the beam leaves the shuttle. It shares the beam's parent.</summary>
    [Export]
    public Node3D Emitter { get; set; } = null!;

    /// <summary>Draws the beam from the emitter to <paramref name="target"/>, a point in the world.</summary>
    public void Reach(Vector3 target)
    {
        BeamLines.Run(this, Emitter.Position, GetParent<Node3D>().ToLocal(target));
        Visible = true;
    }
}
