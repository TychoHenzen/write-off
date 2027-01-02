using System;
using Godot;
using WriteOff.Core.Eva;

namespace WriteOff.Game.Common;

/// <summary>
/// Flies a body on thrusters, as the suit and the shuttle both fly. Each physics tick it reads the controls and the
/// mouse travel since the last tick, asks <see cref="EvaSuit"/> for the new orientation and velocity, and lets the
/// engine move the body and resolve collisions.
/// </summary>
public sealed class Thrusters
{
    private readonly EvaSuit _suit;
    private readonly Func<Vector3, Vector3, double, Vector3>? _travelLimit;
    private Vector2 _look;
    private float _rollRate;

    public Thrusters(EvaTunables tunables, Func<Vector3, Vector3, double, Vector3>? travelLimit = null)
    {
        _suit = new EvaSuit(tunables);
        _travelLimit = travelLimit;
    }

    /// <summary>Adds the mouse travel of <paramref name="event"/> to the next tick's look.</summary>
    public void Look(InputEvent @event) => _look += MouseLook.Travel(@event);

    /// <summary>
    /// Moves <paramref name="body"/> by one tick of <paramref name="delta"/> seconds. The thrust and the look keep
    /// <paramref name="response"/> of their strength, as a tired player's controls do.
    /// </summary>
    public void Fly(CharacterBody3D body, double delta, float response = 1)
    {
        var input = InputOwnership.GameplayEnabled
            ? EvaControls.Read(action => InputOwnership.Strength(action) * response, _look.ToNumerics() * response)
            : new EvaInput();
        _look = Vector2.Zero;
        var before = new EvaPose(body.Quaternion.ToNumerics(), body.Velocity.ToNumerics()) { RollRate = _rollRate };
        var pose = _suit.Step(before, input, (float)delta);
        body.Quaternion = pose.Orientation.ToGodot();
        var velocity = pose.Velocity.ToGodot();
        body.Velocity = _travelLimit?.Invoke(body.GlobalPosition, velocity, delta) ?? velocity;
        _rollRate = pose.RollRate;
        body.MoveAndSlide();
    }

    /// <summary>Forgets the look and the roll gathered so far, as when the body is set down somewhere new.</summary>
    public void Stop()
    {
        _look = Vector2.Zero;
        _rollRate = 0;
    }
}
