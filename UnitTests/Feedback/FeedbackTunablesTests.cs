using WriteOff.Core.Feedback;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackTunablesTests
{
    [Fact]
    public static void Problems_UserFolder_None() =>
        Assert.Empty(new FeedbackTunables { Folder = "user://feedback" }.Problems());

    [Fact]
    public static void Problems_FolderOutsideUser_NamesTheFolder() =>
        Assert.Equal(
            ["folder must start with user://, was res://feedback"],
            new FeedbackTunables { Folder = "res://feedback" }.Problems());
}
