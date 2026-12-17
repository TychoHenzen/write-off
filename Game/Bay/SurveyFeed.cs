using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Tells the drop survey which free pieces are in the fields, and which left since it last looked. It reads only the
/// bodies that may have moved: the awake ones, and those whose piece, sleep or field changed since the last refresh.
/// </summary>
public sealed class SurveyFeed
{
    private readonly DropSurvey _survey;
    private readonly CatchFields _fields;
    private readonly FreePieces _free;
    private readonly Dictionary<RigidBody3D, Piece> _noted = [];
    private readonly HashSet<RigidBody3D> _dirty = [];

    public SurveyFeed(DropSurvey survey, CatchFields fields, FreePieces free)
    {
        _survey = survey;
        _fields = fields;
        _free = free;
    }

    /// <summary>
    /// Notes each body that may have moved as it is now, and forgets the piece of each one that left the fields or
    /// changed its piece. The centres are in the local frame of <paramref name="frame"/>.
    /// </summary>
    public void Refresh(Node3D frame)
    {
        // ASSUMPTION: a body asleep in a field moves only through a change FreePieces reports (Carry, Wake, Stop or
        // the sleep signal); the grapple wakes a piece before it pulls.
        _dirty.UnionWith(_free.Awake);
        _dirty.UnionWith(_free.TakeChanged());
        _dirty.UnionWith(_fields.TakeTouched());
        foreach (var body in _dirty)
        {
            Follow(body, frame);
        }

        _dirty.Clear();
    }

    /// <summary>The bodies that carry <paramref name="pieces"/>, as the survey last noted them.</summary>
    public IReadOnlyList<RigidBody3D> BodiesOf(IEnumerable<Piece> pieces)
    {
        var wanted = pieces.ToHashSet();
        return [.. _noted.Where(entry => wanted.Contains(entry.Value)).Select(entry => entry.Key)];
    }

    // Only what touches a field: the drop points sit in the bay's frame, and each field is its box. ASSUMPTION: a piece
    // whose centre of mass is in a box touches the box's field. A hollow piece, such as a ring of frames around a box,
    // can float with its centre inside and no frame touching; it goes uncounted, as the field does not draw it in
    // either.
    private void Follow(RigidBody3D body, Node3D frame)
    {
        var now = _fields.Catches(body) ? _free.LooseOf(body, frame) : null;
        if (_noted.Remove(body, out var before) && !ReferenceEquals(before, now?.Piece))
        {
            _survey.Forget(before);
        }

        if (now is null)
        {
            return;
        }

        _survey.Note(now);
        _noted[body] = now.Piece;
    }
}
