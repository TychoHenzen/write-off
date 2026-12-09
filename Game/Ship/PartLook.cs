using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// How one part is drawn: its surface, its paint under the scanner's material overlay, the model it is drawn as in
/// place of its box, if it has one, and what is drawn over it for the marks of the ship's past, if it carries any.
/// </summary>
public sealed record PartLook(Material Surface, Material Overlay, ModelLook? Model, Material? Mark);
