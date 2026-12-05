namespace WriteOff.Core.Generation;

/// <summary>One cable or pipe of a ship, as the stretches it runs through the modules.</summary>
public sealed record ShipLine(NetworkKind Network, IReadOnlyList<LineRun> Runs);
