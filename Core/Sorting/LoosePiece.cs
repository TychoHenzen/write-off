using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>A free piece, and where its centre of mass is now, in metres in the bay's frame.</summary>
public sealed record LoosePiece(Piece Piece, Vector3 Center);
