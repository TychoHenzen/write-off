namespace WriteOff.Core.Bay;

/// <summary>
/// One moment of the jaws drawing a wreck in. <paramref name="Reach"/> is how far each beam has reached toward the
/// wreck, and <paramref name="Pull"/> how far the wreck has come from the capture zone to the berth, both from 0 to 1.
/// </summary>
public readonly record struct DrawStep(float Reach, float Pull)
{
    /// <summary>Whether the wreck has arrived in the berth.</summary>
    public bool Done => Pull >= 1;
}
