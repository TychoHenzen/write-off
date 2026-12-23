namespace WriteOff.Core.Generation.Hull;

/// <summary>Modules that one skin wraps end to end: the whole spine, or one pod alone.</summary>
/// <param name="Prefix">What the ids of its slabs start with.</param>
/// <param name="Rooms">Its modules, front to back.</param>
internal sealed record SkinRun(string Prefix, IReadOnlyList<Room> Rooms)
{
    /// <summary>The id of the plate that closes its stern.</summary>
    public string Stern => $"{Prefix}-stern";

    public float Length => Rooms[^1].End - Rooms[0].Start;

    public static IEnumerable<SkinRun> Of(HullPlan plan) =>
        plan.Pods.Select(pod => new SkinRun($"{SkinParts.Prefix}{pod.Id}", [pod]))
            .Prepend(new SkinRun($"{SkinParts.Prefix}hull", plan.Rooms));
}
