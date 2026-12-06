namespace WriteOff.Core.Generation;

/// <summary>
/// The stretch of a cable or pipe inside one module. <c>Module</c> is that module's position in
/// <see cref="GeneratedShip.Modules"/>, counted from 0 at the front.
/// </summary>
public sealed record LineRun(int Module, RunPlace Place)
{
    /// <summary>The word stencilled along a pipe under the deck, or empty when it has none.</summary>
    public string Stencil { get; init; } = "";
}
