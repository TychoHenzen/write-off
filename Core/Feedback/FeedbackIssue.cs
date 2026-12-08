namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    private const string UserData = @"%APPDATA%\Godot\app_userdata\Write-off\";

    /// <summary>The issue's title, which carries the player's words.</summary>
    public static string Title(FeedbackReport report) => $"Feedback: {report.Text}";

    /// <summary>The report as saved, then the folder it was saved to.</summary>
    public static string Body(FeedbackReport report, string folder) =>
        $"{FeedbackMarkdown.Render(report)}\nReport folder: `{PublicPath(folder)}`\n";

    /// <summary>
    /// A <c>user://</c> folder as a Windows path through <c>%APPDATA%</c>. The issue is public,
    /// and this form shows no Windows user name.
    /// </summary>
    private static string PublicPath(string folder) =>
        folder.Replace("user://", UserData, StringComparison.Ordinal).Replace('/', '\\');
}
