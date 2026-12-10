using WriteOff.Core.Feedback;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="FeedbackSmoke"/>: the game's own runner of gh, pointed at commands that never reach GitHub.
/// git stands in for gh to show that the input arrives byte for byte, and a command no machine has shows what a
/// missing gh reads as.
/// </summary>
public static class GitHubCliChecks
{
    // git's object id of the five bytes "hello", so one byte more or less on the way in gives another id.
    private const string HelloId = "b6fc4c620b67d95f953a5c1c1230aaab5db5a1b0";

    public static void Expect()
    {
        var id = new GitHubCli("git").Run(["hash-object", "--stdin"], "hello").Trim();
        SmokeChecks.ExpectEqual(id, HelloId, "what the command read from its input");
        var missing = ReasonOfMissingCommand();
        SmokeChecks.ExpectEqual(missing, "the GitHub command-line tool (gh) is not installed", "a missing gh's reason");
    }

    private static string ReasonOfMissingCommand()
    {
        try
        {
            new GitHubCli("write-off-no-such-gh").Run([]);
            return "none, because it ran";
        }
        catch (GitHubCliException failure)
        {
            return failure.Reason;
        }
    }
}
