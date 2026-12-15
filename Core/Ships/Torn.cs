using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>A cut that the air of a blowout makes, and how fast the piece it sets loose flies.</summary>
/// <param name="Cut">The cut, made on the ship that the cut before it left.</param>
/// <param name="Velocity">The velocity of the piece the cut sets loose, in metres a second in the ship's frame.</param>
public readonly record struct Torn(Severance Cut, Vector3 Velocity);
