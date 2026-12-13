using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's autopilot for a close pass: it flies the shuttle in to the pass point of a wreck, facing the wreck,
/// and gives the controls back on arrival.
/// </summary>
public sealed class PassPilot(ClosePassFlight pass)
{
    private Vector3? _point;
    private Vector3 _wreck;

    /// <summary>Whether the shuttle is still flying itself in.</summary>
    public bool Active => _point is not null;

    /// <summary>
    /// Starts <paramref name="craft"/> flying in to pass the wreck whose middle is at <paramref name="wreck"/>, from
    /// rest, when the wreck is near enough, and gives what the cockpit says about it.
    /// </summary>
    public string Start(CharacterBody3D craft, Vector3 wreck)
    {
        var approach = pass.Approach(craft.GlobalPosition.ToNumerics(), wreck.ToNumerics());
        if (approach.PassPoint is { } point)
        {
            _wreck = wreck;
            _point = point.ToGodot();
            craft.Velocity = Vector3.Zero;
        }

        return approach.Notice;
    }

    /// <summary>Drops the flight in, as when the shuttle is set down somewhere new.</summary>
    public void Cancel() => _point = null;

    /// <summary>Flies <paramref name="craft"/> toward the pass point for <paramref name="delta"/> seconds.</summary>
    public void Fly(Node3D craft, double delta)
    {
        var point = _point!.Value;
        var step = pass.Step(craft.GlobalPosition.ToNumerics(), point.ToNumerics(), (float)delta);
        craft.GlobalPosition = step.ToGodot();
        craft.LookAt(_wreck);
        _point = craft.GlobalPosition == point ? null : point;
    }
}
