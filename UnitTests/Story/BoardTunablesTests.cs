using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class BoardTunablesTests
{
    private static readonly BoardTunables Shipped = DataFile.Load<BoardTunables>("board.json");

    [Fact]
    public static void Problems_TheShippedFile_AreNone() => Assert.Empty(Shipped.Problems());

    [Fact]
    public static void Problems_ACardWiderThanItsColumn_AreListed() =>
        Assert.Contains(
            "card_width must be less than column_width",
            (Shipped with { CardWidth = Shipped.ColumnWidth }).Problems());

    [Fact]
    public static void Problems_ACardTallerThanItsRow_AreListed() =>
        Assert.Contains(
            "card_height must be less than row_spacing",
            (Shipped with { CardHeight = Shipped.RowSpacing }).Problems());

    [Fact]
    public static void Problems_FewerMaxColumnsThanMinColumns_AreListed() =>
        Assert.Contains(
            "max_columns must be at least min_columns",
            (Shipped with { MaxColumns = Shipped.MinColumns - 1 }).Problems());

    [Fact]
    public static void Problems_NoReach_AreListed() => Assert.NotEmpty((Shipped with { Reach = 0 }).Problems());

    [Fact]
    public static void Problems_NoColumnsOrRows_AreListed()
    {
        Assert.NotEmpty((Shipped with { MinColumns = 0 }).Problems());
        Assert.NotEmpty((Shipped with { MinRows = 0 }).Problems());
    }

    [Fact]
    public static void Problems_NoNoticeTimeOrMarginOrHeadingOrRowOrColumn_AreListed()
    {
        Assert.NotEmpty((Shipped with { NoticeSeconds = 0 }).Problems());
        Assert.NotEmpty((Shipped with { Margin = 0 }).Problems());
        Assert.NotEmpty((Shipped with { HeadingHeight = 0 }).Problems());
        Assert.NotEmpty((Shipped with { RowSpacing = 0 }).Problems());
        Assert.NotEmpty((Shipped with { ColumnWidth = 0 }).Problems());
    }
}
