using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Bay;

/// <summary>The solid card of one pin on the corkboard, which the player's crosshair ray hits.</summary>
public partial class PinBody : StaticBody3D
{
    /// <summary>The pin this card shows.</summary>
    public PinId Pin { get; set; }
}
