using WriteOff.Core.Feedback;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackTunablesTests
{
    [Theory]
    [InlineData("user://feedback")]
    [InlineData("user://feedback/")]
    public static void Problems_FolderDirectlyUnderUser_None(string folder) =>
        Assert.Empty(new FeedbackTunables { Folder = folder, LogLines = 200, NoticeSeconds = 6 }.Problems());

    [Fact]
    public static void Problems_FolderOutsideUser_NamesTheFolder() =>
        Assert.Equal(
            ["folder must start with user://, was res://feedback"],
            new FeedbackTunables { Folder = "res://feedback", LogLines = 200, NoticeSeconds = 6 }.Problems());

    [Fact]
    public static void Problems_FolderNestedUnderUser_NamesTheFolder() =>
        Assert.Equal(
            ["folder must be directly under user://, was user://reports/feedback"],
            new FeedbackTunables { Folder = "user://reports/feedback", LogLines = 200, NoticeSeconds = 6 }.Problems());

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public static void Problems_LogLinesNotAboveZero_NamesThem(int lines) =>
        Assert.Equal(
            [$"log_lines must be above 0, was {lines}"],
            new FeedbackTunables { Folder = "user://feedback", LogLines = lines, NoticeSeconds = 6 }.Problems());

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public static void Problems_NoticeSecondsNotAboveZero_NamesThem(double seconds) =>
        Assert.Equal(
            [$"notice_seconds must be above 0, was {seconds}"],
            new FeedbackTunables { Folder = "user://feedback", LogLines = 200, NoticeSeconds = seconds }.Problems());
}
