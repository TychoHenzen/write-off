using System;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// One part cut off a wreck, on its way from the hull into the cargo net along a <see cref="FlightPath"/>. Its mesh
/// keeps its own shape and look, and it turns upright as it travels. From the cockpit it looks as big as it did on the
/// wreck until the last stretch, when it shrinks to the size of a slot of the net, where it comes to rest. A glow and
/// a trail go with it and go out when it lands.
/// </summary>
public sealed class PartFlight
{
    // How much of a slot the part's longest side fills once it is in the net.
    private const float Fill = 0.9f;

    // How small a part may look at the start, as a share of how big it looks in the net, so a far part is no dot.
    private const float Smallest = 0.5f;

    // The share of the flight after which the part's look turns to its look in the net.
    private const float Shrinking = 0.6f;

    private readonly FlightPath _path;
    private readonly Transform3D _from;
    private readonly Vector3 _middle;
    private readonly float _length;
    private readonly float _before;
    private readonly float _after;
    private double _age;

    /// <summary>
    /// Starts <paramref name="mesh"/>, a part's mesh that is already a child of the net, along <paramref name="path"/>.
    /// </summary>
    public PartFlight(MeshInstance3D mesh, FlightPath path, PartGlow glow)
    {
        Mesh = mesh;
        Glow = glow;
        _path = path;
        _from = mesh.Transform;
        var box = mesh.GetAabb();
        _middle = box.GetCenter();
        _length = Math.Max(Math.Max(box.Size.X, box.Size.Y), Math.Max(box.Size.Z, 0.001f));
        _after = NetFrame.Cell * Fill / path.Distance(path.At(path.Seconds));
        var real = _from.Basis.Scale.X * _length / path.Distance(_from * _middle);
        _before = Math.Max(real, _after * Smallest);
    }

    /// <summary>The part's mesh.</summary>
    public MeshInstance3D Mesh { get; }

    /// <summary>The glow and trail that go with the part. It is out once the part has come to rest.</summary>
    public PartGlow Glow { get; }

    /// <summary>Whether the part has come to rest in its slot.</summary>
    public bool Arrived => _age >= _path.Seconds;

    /// <summary>Moves the part on by <paramref name="seconds"/>.</summary>
    public void Fly(double seconds)
    {
        _age = Math.Min(_age + seconds, _path.Seconds);
        var along = _path.Along(_age);
        var point = _path.At(_age);
        var look = Mathf.Lerp(_before, _after, FlightPath.Ease((along - Shrinking) / (1 - Shrinking)));
        var turn = _from.Basis.GetRotationQuaternion().Slerp(Quaternion.Identity, FlightPath.Ease(along));
        var basis = new Basis(turn).Scaled(Vector3.One * (look * _path.Distance(point) / _length));
        Mesh.Transform = new Transform3D(basis, point - (basis * _middle));
        Glow.Follow(_path, _age);
        if (Arrived)
        {
            Glow.Out();
        }
    }
}
