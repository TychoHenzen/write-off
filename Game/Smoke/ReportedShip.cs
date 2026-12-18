using System;
using System.Linq;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>What a feedback report taken in the bay as it is now says about the ship in the jaws.</summary>
public static class ReportedShip
{
    private const string Prefix = "- Docked ship: ";

    /// <summary>Expects the report's line about the docked ship to read <paramref name="line"/>.</summary>
    public static void Expect(BreakingBay bay, string line)
    {
        var scene = FeedbackCapture.Take(bay).Scene;
        var report = new FeedbackReport { Text = "", Scene = scene, HasScreenshot = false, Log = [] };
        var lines = FeedbackMarkdown.Render(report).Split('\n');
        var found = lines.Single(each => each.StartsWith(Prefix, StringComparison.Ordinal));
        SmokeChecks.ExpectEqual(found, line, "the report's line about the docked ship");
    }
}
