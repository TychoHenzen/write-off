using Godot;

namespace WriteOff.Game.Ship;

/// <summary>How one part is drawn: its surface, and its paint under the scanner's material overlay.</summary>
public sealed record PartLook(Material Surface, Material Overlay);
