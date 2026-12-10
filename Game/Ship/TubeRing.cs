using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// One ring of a tube: its points in order around it, and the colour they carry. All points at one spot close the
/// tube there, as a cap or a tip.
/// </summary>
internal readonly record struct TubeRing(IReadOnlyList<Vector3> Points, Color Colour);
