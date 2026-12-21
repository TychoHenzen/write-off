using System.Globalization;
using WriteOff.Core.Grappling;

namespace WriteOff.Core.Tools;

/// <summary>The grapple's line on the tool panel: what it holds, or what it can do with the piece in sight.</summary>
public static class GrappleReadout
{
    /// <summary>The line, or an empty one when the grapple holds nothing and its ray is on nothing.</summary>
    public static string Of(Grapple grapple)
    {
        if (grapple.Tether is not null)
        {
            return Invariant($"Holding at {grapple.Tether.Length:0.#} m");
        }

        return grapple.Sight?.Verdict switch
        {
            HookVerdict.Hookable => "Hold to hook",
            HookVerdict.HeldByBeams => "Held by the beams",
            HookVerdict.Tearable => grapple.TearFraction is { } done
                ? Invariant($"Tearing loose: {done * 100:0}%")
                : "Hold to tear it loose",
            HookVerdict.TooHeavy => Invariant($"Too heavy: the grapple moves up to {grapple.MaxMass:0} kg"),
            _ => string.Empty,
        };
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
