using System.Text.Json;

namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    private const string UserData = @"%APPDATA%\Godot\app_userdata\Write-off\";

    // GitHub's node ids for the Write-Off Project board, its Status field, and that field's Backlog option.
    private const string BoardId = "PVT_kwHOAFboXs4Bt4_-";
    private const string StatusFieldId = "PVTSSF_lAHOAFboXs4Bt4_-zhsAHVc";
    private const string BacklogOptionId = "9e5e1259";

    private const string ItemsQuery =
        "query($url: URI!) { resource(url: $url) { ... on Issue { "
        + "projectItems(first: 10) { nodes { id project { id } } } } } }";

    // The exit code gh documents for a command that needs a login.
    private const int NoLoginExitCode = 4;

    /// <summary>Files the report as an issue and sets its item on the Project board to Backlog.</summary>
    public static FeedbackFiling File(FeedbackReport report, string folder, IGitHubCli gitHub)
    {
        try
        {
            FileOnBoard(report, folder, gitHub);
            return new FeedbackFiling(Problem: null);
        }
        catch (GitHubCliException failure) when (failure.ExitCode == NoLoginExitCode)
        {
            return new FeedbackFiling("no GitHub login on this machine");
        }
    }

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

    /// <summary>The line that tells the player where the report was saved and why no issue was filed.</summary>
    public static string UnfiledNotice(string folder, string reason) =>
        $"Feedback saved to {folder}, but no GitHub issue was filed: {reason}";

    /// <summary>Runs the <c>gh</c> commands that create the issue and set its board item to Backlog.</summary>
    private static void FileOnBoard(FeedbackReport report, string folder, IGitHubCli gitHub)
    {
        var address = gitHub.Run(CreateArguments(report, folder)).Trim();
        // ASSUMPTION: gh has put the new issue on the board by the time it returns, so one lookup finds the item.
        var reply = gitHub.Run(ItemsArguments(address));
        gitHub.Run(BacklogArguments(BoardItemId(reply)));
    }

    /// <summary>The arguments that make <c>gh</c> list the board items of the issue at the address.</summary>
    private static IReadOnlyList<string> ItemsArguments(string address) =>
        ["api", "graphql", "-f", $"query={ItemsQuery}", "-f", $"url={address}"];

    /// <summary>The id of the issue's item on the Write-Off board, from the reply to the items query.</summary>
    private static string BoardItemId(string reply)
    {
        using var json = JsonDocument.Parse(reply);
        var items = json.RootElement.GetProperty("data").GetProperty("resource").GetProperty("projectItems");
        var item = items.GetProperty("nodes").EnumerateArray()
            .Single(node => node.GetProperty("project").GetProperty("id").GetString() == BoardId);
        return item.GetProperty("id").GetString()!;
    }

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
