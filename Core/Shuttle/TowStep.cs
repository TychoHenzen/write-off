namespace WriteOff.Core.Shuttle;

/// <summary>Whether the beam holds a wreck after a control, and what the cockpit says about it.</summary>
public sealed record TowStep(TowState State, string Notice);
