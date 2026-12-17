using WriteOff.Core.Field;

namespace WriteOff.Game.Shuttle;

/// <summary>What one flight's cutting works with: the net's contents, the cutting beam and the net's model.</summary>
public sealed record StripGear(CargoNet Net, CutRig Rig, NetModel Cargo);
