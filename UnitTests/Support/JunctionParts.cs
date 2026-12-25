using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>The parts that hang on a junction box and are not what holds it up.</summary>
internal static class JunctionParts
{
    /// <summary>Whether <paramref name="joint"/> joins a box's own lid or stub.</summary>
    public static bool OnTheBox(JointDefinition joint) => OnTheBox(joint.A) || OnTheBox(joint.B);

    /// <summary>Whether <paramref name="id"/> is the id of a box's own lid or one of its cable stubs.</summary>
    public static bool OnTheBox(string id) =>
        id.Contains("-junction-lid-", StringComparison.Ordinal)
        || id.Contains("-junction-stub-", StringComparison.Ordinal);
}
