using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// The cargo hold of the seed 1 hauler, which holds its air: five crates and a fuel tank bolted to its deck, a power
/// cable along the inside of its port wall, and port and starboard wall plates, each bolted to the rings at its ends.
/// </summary>
internal static class Hold
{
    public static readonly HazardTunables Hazards = DataFile.Load<HazardTunables>("hazards.json");

    public static StructureGraph Graph { get; } = Hauled.Graph(1);

    /// <summary>The first joint that holds both parts.</summary>
    public static Joint Between(string one, string other) => Graph.Joints.First(
        joint => (joint.A.Value, joint.B.Value) == (one, other) || (joint.A.Value, joint.B.Value) == (other, one));

    /// <summary>The cut of the first joint that holds both parts, with no slag.</summary>
    public static Severance Cut(string one, string other) => Severing.Sever(Graph, Between(one, other).Id, 0);

    /// <summary>The ship after every cut of the blast that <paramref name="cut"/> set off.</summary>
    public static StructureGraph AfterTheBlast(Severance cut) =>
        Blowout.Tear(cut, Hazards).Select(torn => torn.Cut.Graph).LastOrDefault() ?? cut.Graph;
}
