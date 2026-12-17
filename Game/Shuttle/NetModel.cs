using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's cargo net as the pilot sees it through the cockpit window: a frame of cord ahead of the nose, and in
/// it a mesh for each part the net holds. A part cut off a wreck flies from the hull into the net, and stays there for
/// the rest of the flight, until the shuttle lands and the net is emptied.
/// </summary>
public partial class NetModel : Node3D
{
    private readonly List<PartFlight> _parts = [];

    /// <summary>The material of the net's cords.</summary>
    [Export]
    public Material Cord { get; set; } = null!;

    /// <summary>The mesh of each part the net holds or is taking in, in the order they were cut.</summary>
    public IEnumerable<MeshInstance3D> Meshes => _parts.Select(part => part.Mesh);

    /// <summary>How many of the parts have come to rest in the net.</summary>
    public int Arrived => _parts.Count(part => part.Arrived);

    public override void _Ready() => AddChild(NetFrame.Build(Cord));

    public override void _PhysicsProcess(double delta)
    {
        foreach (var part in _parts.Where(part => !part.Arrived))
        {
            part.Fly(delta);
        }
    }

    /// <summary>Takes <paramref name="mesh"/>, the mesh of a part just cut off a wreck, into the net.</summary>
    public void Take(MeshInstance3D mesh)
    {
        mesh.Reparent(this);
        _parts.Add(new PartFlight(mesh, NetFrame.SlotOf(_parts.Count)));
    }

    /// <summary>Empties the net, as the shuttle's landing does.</summary>
    public void Empty()
    {
        foreach (var part in _parts)
        {
            part.Mesh.QueueFree();
        }

        _parts.Clear();
    }
}
