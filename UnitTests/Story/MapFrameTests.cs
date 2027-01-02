using System.Numerics;
using WriteOff.Core.Story;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class MapFrameTests
{
    private static readonly Vector2[] Points = [new(-720, 720), new(700, -700), new(0, 2600), new(-800, -800)];

    [Theory]
    [InlineData(1000, 600)]
    [InlineData(400, 900)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    public static void Fit_AnyPanel_PutsEveryPointInsideIt(float width, float height)
    {
        var room = new Vector2(width, height);

        var frame = MapFrame.Fit(Points, room);

        var space = Vector2.Max(room, Vector2.One);
        Assert.All(Points, point =>
        {
            var on = frame.ToPanel(point);
            Assert.InRange(on.X, -0.01f, space.X + 0.01f);
            Assert.InRange(on.Y, -0.01f, space.Y + 0.01f);
        });
    }

    [Fact]
    public static void Fit_ARoomWithNoSize_KeepsAPositiveScale()
    {
        Assert.True(MapFrame.Fit(Points, Vector2.Zero).Scale > 0);
    }

    [Fact]
    public static void Fit_AWidePanel_StopsAtTheTallerAxis()
    {
        var frame = MapFrame.Fit(Points, new Vector2(2000, 520));

        Assert.Equal(520f / 3400f, frame.Scale, 4);
    }

    [Fact]
    public static void Fit_Points_AreCentredOnThePanel()
    {
        var frame = MapFrame.Fit([new Vector2(100, 100), new Vector2(300, 200)], new Vector2(1000, 1000));

        var middle = (frame.ToPanel(new Vector2(100, 100)) + frame.ToPanel(new Vector2(300, 200))) / 2;
        Assert.Equal(new Vector2(500, 500), middle);
    }

    [Fact]
    public static void Pan_WithoutRefitting_KeepsTheSameWorldPointAtItsNewScreenLocation()
    {
        var frame = MapFrame.Fit(Points, new Vector2(1000, 600));

        var moved = frame.Pan(new Vector2(24, -12));

        Assert.Equal(frame.ToPanel(new Vector2(100, 200)) + new Vector2(24, -12), moved.ToPanel(new Vector2(100, 200)));
    }

    [Fact]
    public static void Zoom_AtTheCursor_KeepsTheWorldPointUnderItInPlace()
    {
        var frame = MapFrame.Fit(Points, new Vector2(1000, 600));
        var cursor = new Vector2(400, 250);
        var worldAtCursor = frame.FromPanel(cursor);

        var zoomed = frame.Zoom(cursor, 2);

        Assert.Equal(cursor, zoomed.ToPanel(worldAtCursor));
        Assert.Equal(frame.Scale * 2, zoomed.Scale);
    }
}
