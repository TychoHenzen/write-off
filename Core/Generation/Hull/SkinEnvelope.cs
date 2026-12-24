namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The face that the skin has to hold at each place along a run: the smallest face that holds every module, does not
/// narrow back between two wider ones and slopes from one module's size to the next over the length that its maker's
/// ramp asks for.
/// </summary>
internal sealed class SkinEnvelope
{
    private readonly Reach _left;
    private readonly Reach _right;
    private readonly Reach _top;
    private readonly Reach _bottom;

    private SkinEnvelope(IReadOnlyList<Plateau> stretches, IReadOnlyList<Cross> faces, SkinTunables skin)
    {
        Reach Side(Func<Cross, float> level) => new(
            [.. stretches.Select((each, at) => each with { Level = level(faces[at]) })],
            skin);

        _left = Side(face => -face.Left);
        _right = Side(face => face.Right);
        _top = Side(face => face.Top);
        _bottom = Side(face => -face.Bottom);
    }

    public static SkinEnvelope Of(Skinning ctx, SkinRun run)
    {
        // ASSUMPTION: the end walls of a run stand up to a plate thick outside the stretch of ship their module
        // takes, so the skin starts and ends that far beyond it.
        var margin = ctx.Plan.Thickness;
        var stretches = run.Rooms.Select((room, at) => new Plateau(
            room.Start - (at == 0 ? margin : 0),
            room.End + (at == run.Rooms.Count - 1 ? margin : 0),
            0)).ToList();
        var faces = run.Rooms.Select(room => Cross.Of(room, ctx.Plan)).ToList();
        return new SkinEnvelope([.. stretches], faces, ctx.Skin);
    }

    /// <summary>The face the skin holds at <paramref name="z"/>.</summary>
    public Cross At(float z)
    {
        var (left, right) = (-_left.At(z), _right.At(z));
        return new Cross((left + right) / 2, (right - left) / 2, _top.At(z), -_bottom.At(z));
    }

    /// <summary>The places where the face stops changing at one rate and starts at another.</summary>
    public IEnumerable<float> Breaks() =>
        _left.Breaks().Concat(_right.Breaks()).Concat(_top.Breaks()).Concat(_bottom.Breaks());
}
