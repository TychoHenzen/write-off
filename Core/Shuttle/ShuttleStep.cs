namespace WriteOff.Core.Shuttle;

/// <summary>Where a control left the shuttle, and what the cockpit says about it.</summary>
public sealed record ShuttleStep(ShuttleState State, string Notice);
