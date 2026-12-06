namespace WriteOff.Core.Generation;

/// <summary>The stretch of one network's line through one room.</summary>
internal readonly record struct LineStretch(NetworkKind Network, Room Room);
