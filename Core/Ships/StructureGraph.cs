namespace WriteOff.Core.Ships;

/// <summary>
/// A ship as parts joined by welds, bolts and clips. The keel is the part the jaws hold. The graph owns its parts
/// and joints and lists both in id order, so whatever reads it sees the same order on every run.
/// </summary>
public sealed class StructureGraph
{
    private readonly SortedDictionary<string, Part> _parts = new(StringComparer.Ordinal);
    private readonly SortedDictionary<int, Joint> _joints = [];
    private readonly Dictionary<PartId, List<JointId>> _jointsByPart = [];

    /// <exception cref="ArgumentException">Two parts or joints share an id, a joint names an unknown part or joins
    /// a part to itself, or the keel is not a part.</exception>
    public StructureGraph(PartId keel, IEnumerable<Part> parts, IEnumerable<Joint> joints)
    {
        foreach (var part in parts)
        {
            _parts.Add(part.Id.Value, part);
            _jointsByPart.Add(part.Id, []);
        }

        foreach (var joint in joints)
        {
            AddJoint(joint);
        }

        Keel = _parts.ContainsKey(keel.Value) ? keel : throw new ArgumentException($"The keel {keel} is not a part.");
    }

    public PartId Keel { get; }

    public IReadOnlyList<Part> Parts => _parts.Values.ToList();

    public IReadOnlyList<Joint> Joints => _joints.Values.ToList();

    /// <summary>Whether the ship still has a part with this id. The strip bench takes parts out of it.</summary>
    public bool Has(PartId id) => _parts.ContainsKey(id.Value);

    /// <summary>The first id of the form stem1, stem2 and so on that no part has.</summary>
    internal PartId FirstFreeId(string stem) => Enumerable.Range(1, int.MaxValue)
        .Select(number => new PartId(FormattableString.Invariant($"{stem}{number}")))
        .First(id => !Has(id));

    /// <exception cref="KeyNotFoundException">No part has this id.</exception>
    public Part Part(PartId id) => _parts[id.Value];

    /// <exception cref="KeyNotFoundException">No joint has this id.</exception>
    public Joint Joint(JointId id) => _joints[id.Value];

    /// <summary>The joints that hold <paramref name="part"/>, in id order.</summary>
    /// <exception cref="KeyNotFoundException">No part has this id.</exception>
    public IReadOnlyList<Joint> JointsOf(PartId part) =>
        _jointsByPart[part].Select(id => _joints[id.Value]).OrderBy(joint => joint.Id.Value).ToList();

    /// <summary>The piece <paramref name="part"/> belongs to: every part it reaches through joints.</summary>
    public Piece PieceOf(PartId part) => new(ConnectedTo(part).Select(Part));

    /// <summary>
    /// Every part that <paramref name="start"/> reaches through joints, <paramref name="start"/> included. With a
    /// <paramref name="link"/>, the walk crosses only a joint whose two parts it accepts.
    /// </summary>
    public IReadOnlySet<PartId> ConnectedTo(PartId start, Func<PartId, PartId, bool>? link = null)
    {
        var reached = new HashSet<PartId> { start };
        var frontier = new Queue<PartId>(reached);
        while (frontier.Count > 0)
        {
            foreach (var next in Neighbours(frontier.Dequeue(), link))
            {
                if (reached.Add(next))
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return reached;
    }

    private IEnumerable<PartId> Neighbours(PartId part, Func<PartId, PartId, bool>? link) =>
        _jointsByPart[part]
            .Select(joint => _joints[joint.Value].Other(part))
            .Where(next => link?.Invoke(part, next) ?? true);

    private void AddJoint(Joint joint)
    {
        var atA = _jointsByPart.GetValueOrDefault(joint.A);
        var atB = _jointsByPart.GetValueOrDefault(joint.B);
        if (joint.A == joint.B || atA is null || atB is null)
        {
            throw new ArgumentException($"Joint {joint.Id} must join two different parts of the ship.");
        }

        _joints.Add(joint.Id.Value, joint);
        atA.Add(joint.Id);
        atB.Add(joint.Id);
    }
}
