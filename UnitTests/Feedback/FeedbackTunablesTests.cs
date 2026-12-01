using WriteOff.Core.Feedback;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackTunablesTests
{
    [Fact]
    public static void Problems_UserFolder_None() =>
        Assert.Empty(
            new FeedbackTunables { Folder = "user://feedback", LogLines = 200, NoticeSeconds = 6 }.Problems());

    [Fact]
    public static void Problems_FolderOutsideUser_NamesTheFolder() =>
        Assert.Equal(
            ["folder must start with user://, was res://feedback"],
            new FeedbackTunables { Folder = "res://feedback", LogLines = 200, NoticeSeconds = 6 }.Problems());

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
