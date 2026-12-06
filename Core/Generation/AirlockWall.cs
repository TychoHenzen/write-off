namespace WriteOff.Core.Generation;

/// <summary>The front or rear wall of an airlock: its name, and where it starts along Z.</summary>
internal readonly record struct AirlockWall(string Name, float From);
