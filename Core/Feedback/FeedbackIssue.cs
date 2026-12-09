namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    private const string UserData = @"%APPDATA%\Godot\app_userdata\Write-off\";

    // How many characters of the player's first line a title keeps.
    private const int TitleLineLength = 80;

    /// <summary>
    /// Files the report as an issue and sets its item on the Project board to Backlog. Once the issue exists the
    /// report counts as filed, even when setting Backlog then fails.
    /// </summary>
    public static FeedbackFiling File(FeedbackReport report, string folder, IGitHubCli gitHub)
    {
        try
        {
            var address = gitHub.Run(CreateArguments(report), Body(report, folder)).Trim();
            return FeedbackFiling.Filed(address, FeedbackBoard.SetBacklog(address, gitHub));
        }
        catch (GitHubCliException failure)
        {
            return FeedbackFiling.Unfiled(failure.Reason);
        }
    }

    /// <summary>The issue's title, which carries the first line of the player's words.</summary>
    public static string Title(FeedbackReport report)
    {
        var line = report.Text.Trim().Split('\n')[0].TrimEnd();
        return $"Feedback: {line[..Math.Min(line.Length, TitleLineLength)]}";
    }

    /// <summary>The report as saved, then the folder it was saved to.</summary>
    public static string Body(FeedbackReport report, string folder) =>
        $"{FeedbackMarkdown.Render(report)}\nReport folder: `{PublicPath(folder)}`\n";

    /// <summary>The arguments that make <c>gh</c> file the report and put the issue on the Project board.</summary>
    // The body goes in on standard input, because with a long log it would not fit on a Windows command line.
    public static IReadOnlyList<string> CreateArguments(FeedbackReport report) =>
    [
        "issue", "create",
        "--repo", "TychoHenzen/write-off",
        "--title", Title(report),
        "--body-file", "-",
        "--project", "Write-Off",
    ];

    /// <summary>The line that tells the player where the report was saved and which issue it became.</summary>
    public static string FiledNotice(string folder, string address) =>
        $"Feedback saved to {folder} and filed as issue #{IssueNumber(address)}";

    /// <summary>The line that tells the player where the report was saved and why no issue was filed.</summary>
    public static string UnfiledNotice(string folder, string reason) =>
        $"Feedback saved to {folder}, but no GitHub issue was filed: {reason}";

    /// <summary>The number at the end of a new issue's address.</summary>
    // ASSUMPTION: the address is the new issue's URL as gh prints it, so it ends in the number and a line break.
    private static string IssueNumber(string address) => address.Trim().Split('/')[^1];

    /// <summary>
    /// A <c>user://</c> folder as a Windows path through <c>%APPDATA%</c>. The issue is public,
    /// and this form shows no Windows user name.
    /// </summary>
    private static string PublicPath(string folder) =>
        folder.Replace("user://", UserData, StringComparison.Ordinal).Replace('/', '\\');
}
