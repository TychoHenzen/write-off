using WriteOff.Core.Feedback;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackTunablesTests
{
    [Fact]
    public static void Problems_UserFolder_None() =>
        Assert.Empty(new FeedbackTunables { Folder = "user://feedback", LogLines = 200 }.Problems());

    [Fact]
    public static void Problems_FolderOutsideUser_NamesTheFolder() =>
        Assert.Equal(
            ["folder must start with user://, was res://feedback"],
            new FeedbackTunables { Folder = "res://feedback", LogLines = 200 }.Problems());

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public static void Problems_LogLinesNotAboveZero_NamesThem(int lines) =>
        Assert.Equal(
            [$"log_lines must be above 0, was {lines}"],
            new FeedbackTunables { Folder = "user://feedback", LogLines = lines }.Problems());
}
