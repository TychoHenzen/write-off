using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>The parts the cargo net holds or is taking in, in the order cut, each on its flight to its slot.</summary>
public sealed class NetLoad
{
    private readonly List<PartFlight> _parts = [];

    /// <summary>How many parts the net holds or is taking in, which is also the slot of the next one.</summary>
    public int Count => _parts.Count;

    /// <summary>The mesh of each part.</summary>
    public IEnumerable<MeshInstance3D> Meshes => _parts.Select(part => part.Mesh);

    /// <summary>The glow of each part that is still in flight.</summary>
    public IEnumerable<PartGlow> Glows => _parts.Select(part => part.Glow).Where(glow => glow.On);

    /// <summary>How many of the parts have come to rest in the net.</summary>
    public int Arrived => _parts.Count(part => part.Arrived);

    /// <summary>Takes in <paramref name="part"/>, which is just starting its flight.</summary>
    public void Add(PartFlight part) => _parts.Add(part);

    /// <summary>Moves the parts that are still in flight on by <paramref name="seconds"/>.</summary>
    public void Fly(double seconds)
    {
        foreach (var part in _parts.Where(part => !part.Arrived))
        {
            part.Fly(seconds);
        }
    }

    /// <summary>Puts the glows out and frees the meshes of all the parts, whether they have landed or not.</summary>
    public void Empty()
    {
        foreach (var part in _parts)
        {
            part.Glow.Out();
            part.Mesh.QueueFree();
        }

        _parts.Clear();
    }
}
