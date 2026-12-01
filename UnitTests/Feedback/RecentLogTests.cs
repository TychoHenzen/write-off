using WriteOff.Core.Feedback;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class RecentLogTests
{
    [Fact]
    public static void Tail_MoreLinesThanCount_KeepsTheNewestInOrder()
    {
        var log = "a\nb\nc\nd\n";

        var tail = RecentLog.Tail(log, 2);

        Assert.Equal(["c", "d"], tail);
    }

    [Fact]
    public static void Tail_CarriageReturnsAndBlankLines_Dropped()
    {
        var log = "a\r\n\r\n  \nb\r\n";

        var tail = RecentLog.Tail(log, 5);

        Assert.Equal(["a", "b"], tail);
    }

    [Fact]
    public static void Tail_EmptyLog_None()
    {
        var log = string.Empty;

        var tail = RecentLog.Tail(log, 3);

        Assert.Empty(tail);
    }
}
