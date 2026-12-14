namespace WriteOff.Core.Shuttle;

/// <summary>
/// Whether the beam holds a wreck after a control, and what the cockpit says about it. <paramref name="Docked"/> is
/// true when the control handed the wreck to the jaws.
/// </summary>
public sealed record TowStep(TowState State, string Notice, bool Docked = false);
