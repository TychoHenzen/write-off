namespace WriteOff.Core.Generation;

/// <summary>
/// One breaker or valve. <c>Fore</c> and <c>Aft</c> are the positions in <see cref="GeneratedShip.Modules"/> of the
/// modules on its front side and its rear side. A fitting inside one module has that module on both sides.
/// </summary>
public sealed record ShipFitting(FittingKind Kind, int Fore, int Aft)
{
    /// <summary>The words painted on it, or empty when its maker leaves it unmarked.</summary>
    public string Label { get; init; } = "";

    /// <summary>Whether it sits where two modules join, rather than inside one.</summary>
    public bool AtJoint => this.Fore != this.Aft;
}
