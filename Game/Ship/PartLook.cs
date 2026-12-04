using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// How one part is drawn: its surface, its paint under the scanner's material overlay, and the model it is drawn as
/// in place of its box, if it has one.
/// </summary>
public sealed record PartLook(Material Surface, Material Overlay, ModelLook? Model);
