using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The parts and joints of a ship while it is put together.</summary>
internal sealed class ShipDraft
{
    private readonly List<PartDefinition> _parts = [];
    private readonly Dictionary<string, PartDefinition> _byId = new(StringComparer.Ordinal);
    private readonly List<JointDefinition> _joints = [];
    private readonly float _boltInset;

    public ShipDraft(float boltInset) => _boltInset = boltInset;

    public void Add(PartDefinition part)
    {
        _byId.Add(part.Id, part);
        _parts.Add(part);
    }

    /// <summary>
    /// Swaps each part that <paramref name="which"/> picks for what <paramref name="change"/> makes of it.
    /// </summary>
    public void Replace(Func<PartDefinition, bool> which, Func<PartDefinition, PartDefinition> change)
    {
        for (var at = 0; at < _parts.Count; at++)
        {
            if (which(_parts[at]))
            {
                _parts[at] = change(_parts[at]);
                _byId[_parts[at].Id] = _parts[at];
            }
        }
    }

    public bool Has(string id) => _byId.ContainsKey(id);

    /// <summary>The parts added so far, in the order they were added.</summary>
    public IReadOnlyList<PartDefinition> Parts => _parts;

    /// <summary>The space each part takes so far.</summary>
    public IEnumerable<Box> Boxes => _parts.Select(part => new Box(part.Center, part.Size));

    /// <summary>One joint in the middle of where the two parts touch.</summary>
    public void Join(JointKind kind, string first, string second) =>
        Fix(kind, [first, second], Contact.Between(_byId[first], _byId[second]).Center);

    /// <summary>One bolt at <paramref name="at"/>, which both parts must reach.</summary>
    public void BoltAt(string first, string second, Vector3 at) => Fix(JointKind.Bolt, [first, second], at);

    /// <summary>One weld at <paramref name="at"/>, which both parts must reach.</summary>
    public void WeldAt(string first, string second, Vector3 at) => Fix(JointKind.Weld, [first, second], at);

    /// <summary>A joint near each end of where the two parts touch.</summary>
    public void Seam(JointKind kind, string first, string second)
    {
        foreach (var at in Contact.Spread(Contact.Between(_byId[first], _byId[second]), _boltInset))
        {
            Fix(kind, [first, second], at);
        }
    }

    /// <summary>The first plate that holds <paramref name="point"/>, or null.</summary>
    public string? PlateAt(Vector3 point) => _parts
        .FirstOrDefault(part => part.Kind == PartKind.Plate && new Box(part.Center, part.Size).Contains(point))?.Id;

    public ShipDefinition ToDefinition(string name) =>
        new ShipDefinition { Name = name, Keel = Frames.Keel, Parts = _parts.ToList(), Joints = _joints.ToList() };

    private void Fix(JointKind kind, IReadOnlyList<string> ends, Vector3 at) =>
        _joints.Add(new JointDefinition { Kind = kind, A = ends[0], B = ends[1], At = at });
}
