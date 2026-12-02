using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The free pieces the survey has noted, each kept under the drop point whose box holds its centre.</summary>
internal sealed class BoxedPieces
{
    private readonly Box[] _boxes;
    private readonly Dictionary<Piece, LoosePiece>[] _inside;

    /// <param name="points">The drop points, in the sorting file's order, which indexes the boxes.</param>
    public BoxedPieces(IReadOnlyList<DropPoint> points)
    {
        _boxes = points.Select(point => point.Box).ToArray();
        _inside = points.Select(_ => new Dictionary<Piece, LoosePiece>()).ToArray();
    }

    /// <summary>The pieces whose centre lies in the box at <paramref name="index"/>, in piece name order.</summary>
    public IReadOnlyList<LoosePiece> In(int index) =>
        _inside[index].Values.OrderBy(entry => entry.Piece.Name, StringComparer.Ordinal).ToList();

    /// <summary>Keeps <paramref name="loose"/> under the box its centre lies in, and under no other.</summary>
    /// <returns>
    /// The indexes of the drop points the piece came into or left. A move inside one box returns none, and the box
    /// keeps the newer centre.
    /// </returns>
    public IReadOnlyList<int> Note(LoosePiece loose) =>
        Enumerable.Range(0, _inside.Length).Where(index => Place(index, loose)).ToList();

    /// <summary>Drops <paramref name="piece"/> from every box.</summary>
    /// <returns>The indexes of the drop points it was in.</returns>
    public IReadOnlyList<int> Forget(Piece piece) =>
        Enumerable.Range(0, _inside.Length).Where(index => _inside[index].Remove(piece)).ToList();

    // ASSUMPTION: a piece is in a drop point when its centre of mass is, wherever its edges reach.
    private bool Place(int index, LoosePiece loose)
    {
        var inside = _inside[index];
        if (!_boxes[index].Contains(loose.Center))
        {
            return inside.Remove(loose.Piece);
        }

        var isNew = !inside.ContainsKey(loose.Piece);
        inside[loose.Piece] = loose;
        return isNew;
    }
}
