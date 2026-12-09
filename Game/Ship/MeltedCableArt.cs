using Godot;

namespace WriteOff.Game.Ship;

/// <summary>What a cable a fire melted is drawn with, which <see cref="MeltedCable"/> builds the shape of.</summary>
[GlobalClass]
public partial class MeltedCableArt : Resource
{
    /// <summary>The melted sheath: it reads the cable's own colour from the mesh and runs its melt over it.</summary>
    [Export]
    public Material Sheath { get; set; } = null!;

    /// <summary>The bare copper core.</summary>
    [Export]
    public Material Core { get; set; } = null!;
}
