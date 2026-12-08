namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    private const string UserData = @"%APPDATA%\Godot\app_userdata\Write-off\";

    // GitHub's node ids for the Write-Off Project board, its Status field, and that field's Backlog option.
    private const string BoardId = "PVT_kwHOAFboXs4Bt4_-";
    private const string StatusFieldId = "PVTSSF_lAHOAFboXs4Bt4_-zhsAHVc";
    private const string BacklogOptionId = "9e5e1259";

    /// <summary>The issue's title, which carries the player's words.</summary>
    public static string Title(FeedbackReport report) => $"Feedback: {report.Text}";

    /// <summary>The report as saved, then the folder it was saved to.</summary>
    public static string Body(FeedbackReport report, string folder) =>
        $"{FeedbackMarkdown.Render(report)}\nReport folder: `{PublicPath(folder)}`\n";

    /// <summary>The arguments that make <c>gh</c> file the report and put the issue on the Project board.</summary>
    public static IReadOnlyList<string> CreateArguments(FeedbackReport report, string folder) =>
    [
        "issue", "create",
        "--repo", "TychoHenzen/write-off",
        "--title", Title(report),
        "--body", Body(report, folder),
        "--project", "Write-Off",
    ];

    /// <summary>The arguments that make <c>gh</c> set a board item's Status to Backlog.</summary>
    public static IReadOnlyList<string> BacklogArguments(string itemId) =>
    [
        "project", "item-edit",
        "--id", itemId,
        "--project-id", BoardId,
        "--field-id", StatusFieldId,
        "--single-select-option-id", BacklogOptionId,
    ];

    /// <summary>The line that tells the player where the report was saved and which issue it became.</summary>
    public static string FiledNotice(string folder, string address) =>
        $"Feedback saved to {folder} and filed as issue #{IssueNumber(address)}";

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
