using Godot;

namespace WriteOff.Game.Bay;

/// <summary>The materials the corkboard is drawn in, which its scene sets.</summary>
public sealed record BoardLook(
    Material Cork, Material Frame, Material Card, Material Picture, Material Pin, Material Held, Material Cord);
