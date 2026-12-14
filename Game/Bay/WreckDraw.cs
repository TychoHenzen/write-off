using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Bay;

/// <summary>
/// The jaws taking in a wreck released in the capture zone. Their beams reach out from the emitters and lock onto the
/// wreck's own body, which they then draw into the berth with each beam following the keel. Once the body stands
/// where the docked ship does, the hauler of the same seed takes its place there, so the player sees the one wreck
/// all the way in.
/// </summary>
public sealed partial class WreckDraw : Node
{
    private BreakingBay _bay = null!;
    private WreckBody _wreck = null!;
    private Docking _docking = null!;
    private DrawTunables _timing = null!;
    private Transform3D _from;
    private Transform3D _to;
    private Vector3[] _holds = [];
    private float _seconds;

    /// <summary>A draw of <paramref name="wreck"/> into the berth of <paramref name="bay"/>, which then shows
    /// <paramref name="docking"/>.</summary>
    public static WreckDraw Of(BreakingBay bay, WreckBody wreck, Docking docking) =>
        new() { _bay = bay, _wreck = wreck, _docking = docking };

    public override void _Ready()
    {
        _timing = DataFiles.Load<BeamTunables>("beams.json").Draw;
        _from = _wreck.GlobalTransform;
        _to = _bay.Ship.GlobalTransform;
        _holds = [.. _bay.Berth.HoldsOf(_docking)];
        _wreck.Hold();
    }

    public override void _PhysicsProcess(double delta)
    {
        _seconds += (float)delta;
        var step = _timing.At(_seconds);
        _wreck.GlobalTransform = _from.InterpolateWith(_to, step.Pull);
        Reach(step.Reach);
        if (step.Done)
        {
            _bay.Berth.Arrive(_docking);
            Abandon();
        }
    }

    /// <summary>
    /// Ends every draw still running in <paramref name="bay"/>, as the jaws let go or dock another ship, which a draw
    /// would later dock its own hauler over. The berth's arrival does not do it, for a draw calls that itself.
    /// </summary>
    public static void AbandonAll(BreakingBay bay) =>
        bay.GetChildren().OfType<WreckDraw>().ToList().ForEach(draw => draw.Abandon());

    /// <summary>Ends the draw and takes the wreck's body out of the bay, as it arrived or as the jaws let go.</summary>
    public void Abandon() => Nodes.Discard([_wreck, this]);

    // Each beam runs from its emitter toward the point of the wreck's keel it will hold, reach of the way.
    private void Reach(float reach)
    {
        var jaws = _bay.Beams;
        foreach (var (emitter, hold) in jaws.Emitters.Zip(_holds))
        {
            EmitterNodes.Aim(emitter, emitter.Position.Lerp(jaws.ToLocal(_wreck.GlobalTransform * hold), reach));
        }
    }
}
