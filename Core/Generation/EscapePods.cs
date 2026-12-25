namespace WriteOff.Core.Generation;

/// <summary>The escape pods a ship was built with, and how many of them the crew launched.</summary>
/// <param name="Cradles">How many pods the ship carried.</param>
/// <param name="Launched">How many of them left the ship, from 0 to <paramref name="Cradles"/>.</param>
public sealed record EscapePods(int Cradles, int Launched)
{
    /// <summary>Whether any pod left the ship, so the crew can have left by pod.</summary>
    public bool AnyLaunched => Launched > 0;
}
