using System;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// One part cut off a wreck, on its way from the hull into the cargo net. Its mesh keeps its own shape and look: it
/// leaves the wreck where it was cut, turns upright and shrinks as it travels, and comes to rest in a slot of the net.
/// </summary>
public sealed class PartFlight
{
    // How long a part takes to travel from the wreck into the net, in seconds.
    private const double TravelSeconds = 1.2;

    // How much of a slot the part fills once it is in the net.
    private const float Fill = 0.85f;

    private readonly Vector3 _middle;
    private readonly Transform3D _from;
    private readonly Vector3 _slot;
    private readonly float _fit;
    private double _age;

    /// <summary>
    /// Starts <paramref name="mesh"/>, a part's mesh that is already a child of the net, from where it is on its way to
    /// <paramref name="slot"/>, a point in the net's frame.
    /// </summary>
    public PartFlight(MeshInstance3D mesh, Vector3 slot)
    {
        Mesh = mesh;
        _slot = slot;
        _from = mesh.Transform;
        _middle = mesh.GetAabb().GetCenter();
        var size = mesh.GetAabb().Size;
        _fit = NetFrame.Cell * Fill / Math.Max(Math.Max(size.X, size.Y), Math.Max(size.Z, 0.001f));
    }

    /// <summary>The part's mesh.</summary>
    public MeshInstance3D Mesh { get; }

    /// <summary>Whether the part has come to rest in its slot.</summary>
    public bool Arrived => _age >= TravelSeconds;

    /// <summary>Moves the part on by <paramref name="seconds"/>.</summary>
    public void Fly(double seconds)
    {
        _age = Math.Min(_age + seconds, TravelSeconds);
        var along = (float)(_age / TravelSeconds);
        var eased = along * along * (3 - (2 * along));
        var turn = _from.Basis.GetRotationQuaternion().Slerp(Quaternion.Identity, eased);
        var basis = new Basis(turn).Scaled(_from.Basis.Scale.Lerp(Vector3.One * _fit, eased));
        var start = _from.Origin + (_from.Basis * _middle);
        Mesh.Transform = new Transform3D(basis, start.Lerp(_slot, eased) - (basis * _middle));
    }
}
