using System.Numerics;
using WriteOff.Core.Bay;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// Where the shipped crater is sure to be open or solid. A point counts as dug out only when even the lowest lumps of
/// the bite reach past it, and as solid only when no lump of either ball reaches it, so these checks hold whatever the
/// noise does.
/// </summary>
internal static class CraterRock
{
    private static readonly CraterLayout Crater = DataFile.Load<CraterLayout>("crater.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    public static bool DugOut(Vector3 point) =>
        point.Y > Bay.Floor && Spread(Crater.Bite, point) < Crater.Bite.Radius - Rise(Crater.Bite);

    public static bool Solid(Vector3 point) =>
        Spread(Crater.Asteroid, point) < Crater.Asteroid.Radius - Rise(Crater.Asteroid)
        && Spread(Crater.Bite, point) > Crater.Bite.Radius + Rise(Crater.Bite);

    // How far the point is from the ball's centre once the ball's stretch is undone, which a lump moves by at most its
    // height.
    private static float Spread(RockBall ball, Vector3 point) => ((point - ball.Center) / ball.Stretch).Length();

    private static float Rise(RockBall ball) => ball.Lumps.Sum(layer => layer.Height);
}
