using Godot;

namespace WriteOff.Game.Common;

/// <summary>A model as loaded: its mesh, and its skin, or null to wear the material of what it stands for.</summary>
public sealed record ModelLook(Mesh Mesh, Material? Skin)
{
    /// <summary>Whether its front, along its own +Z axis, turns to face into the room.</summary>
    public bool FacesRoom { get; init; }

    /// <summary>Whether it stretches to fill its part's whole box, as a frame's model does.</summary>
    public bool FillsBox { get; init; }

    /// <summary>Whether its part's marks are drawn over it. A model with a look of its own turns this off.</summary>
    public bool BearsMarks { get; init; } = true;
}
