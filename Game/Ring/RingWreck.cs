using Godot;
using WriteOff.Core.Scanning;

namespace WriteOff.Game.Ring;

/// <summary>A generated hauler adrift in the ring: what the scans read of it, and its body.</summary>
public readonly record struct RingWreck(Wreck Wreck, StaticBody3D Body);
