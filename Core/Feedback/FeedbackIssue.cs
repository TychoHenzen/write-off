namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    // The issue is public, so it names the user:// folder through %APPDATA%, which shows no Windows user name.
    private const string UserData = @"%APPDATA%\Godot\app_userdata\Write-off\";

    /// <summary>The issue's title, which carries the player's words.</summary>
    public static string Title(FeedbackReport report) => $"Feedback: {report.Text}";

    /// <summary>The report as saved, then the folder it was saved to, given as its <c>user://</c> path.</summary>
    public static string Body(FeedbackReport report, string folder)
    {
        var path = folder.Replace("user://", UserData, StringComparison.Ordinal).Replace('/', '\\');
        return $"{FeedbackMarkdown.Render(report)}\nReport folder: `{path}`\n";
    }
}
