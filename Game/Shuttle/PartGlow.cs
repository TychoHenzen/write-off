using System;
using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The glow of a cut part on its way to the net: a bright ball on the part and a trail of smaller balls back along the
/// way it came, toward the wreck. The balls are drawn without depth, so the hull does not hide them, and each is as
/// wide as a share of its distance from the pilot, so it is about 50 px across at any range. They go out for good
/// when the part comes to rest.
/// </summary>
public sealed class PartGlow
{
    // How many balls trail the part, how many seconds of the flight apart, and how much smaller each is than the last.
    private const int Trail = 10;
    private const double Spacing = 0.06;
    private const float Taper = 0.07f;

    // The width of the ball on the part as a share of its distance from the pilot: about 50 px of the 720 px screen.
    private const float Share = 0.12f;

    private readonly List<Node3D> _balls = [];

    /// <summary>Lights a glow made of <paramref name="scene"/> under <paramref name="parent"/>.</summary>
    public PartGlow(PackedScene scene, Node3D parent)
    {
        for (var index = 0; index <= Trail; index++)
        {
            var ball = scene.Instantiate<Node3D>();
            parent.AddChild(ball);
            _balls.Add(ball);
        }
    }

    /// <summary>Whether the glow is lit. It is not once <see cref="Out"/> has put it out.</summary>
    public bool On => _balls.Count > 0;

    /// <summary>The ball on the part.</summary>
    public Node3D Head => _balls[0];

    /// <summary>The ball at the far end of the trail.</summary>
    public Node3D Tail => _balls[^1];

    /// <summary>Puts the ball on the part where it is at <paramref name="age"/> seconds, with its trail.</summary>
    public void Follow(FlightPath path, double age)
    {
        for (var index = 0; index < _balls.Count; index++)
        {
            var point = path.At(Math.Max(0, age - (index * Spacing)));
            _balls[index].Position = point;
            _balls[index].Scale = Vector3.One * (path.Distance(point) * Share * (1 - (index * Taper)));
        }
    }

    /// <summary>Puts the glow and its trail out.</summary>
    public void Out()
    {
        foreach (var ball in _balls)
        {
            ball.QueueFree();
        }

        _balls.Clear();
    }
}
