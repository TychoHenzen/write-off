namespace WriteOff.Core.Generation;

/// <summary>
/// One breaker or valve. <c>Fore</c> and <c>Aft</c> are the positions in <see cref="GeneratedShip.Modules"/> of the
/// modules on its front side and its rear side.
/// </summary>
public sealed record ShipFitting(FittingKind Kind, int Fore, int Aft);
