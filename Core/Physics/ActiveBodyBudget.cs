namespace WriteOff.Core.Physics;

/// <summary>
/// The cap on awake free pieces. Jolt puts a piece to sleep once it is idle, but nothing in the bay slows a drifting
/// piece, so a cloud of debris would stay awake for ever and cost a physics step each frame. Past the cap, the pieces
/// with the weakest claim go to sleep.
/// </summary>
public sealed class ActiveBodyBudget
{
    public ActiveBodyBudget(PhysicsTunables tunables) => Cap = tunables.ActiveBodyCap;

    /// <summary>The most free pieces that may be awake at once.</summary>
    public int Cap { get; }

    /// <summary>
    /// Which of <paramref name="awake"/> to put to sleep: each one past the cap, strongest claim first. A piece in use
    /// ranks first, then the nearer to the player, then the earlier in the list.
    /// </summary>
    public IReadOnlyList<T> OverCap<T>(IReadOnlyList<T> awake, Func<T, BodyClaim> claimOf) =>
        awake.Select(body => new Ranked<T>(body, claimOf(body)))
            .OrderByDescending(ranked => ranked.Claim.InUse)
            .ThenBy(ranked => ranked.Claim.Distance)
            .Skip(Cap)
            .Select(ranked => ranked.Body)
            .ToList();

    private sealed record Ranked<T>(T Body, BodyClaim Claim);
}
