using WriteOff.Core.Saves;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SaveTunablesTests
{
    [Fact]
    public static void Problems_TheShippedFile_AreNone() =>
        Assert.Empty(DataFile.Load<SaveTunables>("saves.json").Problems());

    [Theory]
    [InlineData("saves", 4)]
    [InlineData("user://", 4)]
    [InlineData("user://saves", 0)]
    public static void Problems_AFolderOutsideUserDataOrNoNoticeTime_AreListed(string folder, double seconds)
    {
        var tunables = new SaveTunables { Folder = folder, NoticeSeconds = seconds };

        Assert.NotEmpty(tunables.Problems());
    }
}
