using System.Numerics;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>Vector assertions with a float tolerance.</summary>
internal static class AssertVector
{
    private const float Tolerance = 1e-4f;

    public static void Near(Vector3 expected, Vector3 actual) =>
        Assert.True(Vector3.Distance(expected, actual) < Tolerance, $"Expected {expected}, was {actual}.");
}
