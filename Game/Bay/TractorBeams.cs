using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>The cluster of tractor beams round the work area. Each node under it is one beam's emitter.</summary>
public partial class TractorBeams : Node3D
{
    public IReadOnlyList<Node3D> Emitters => GetChildren().OfType<Node3D>().ToList();
}
