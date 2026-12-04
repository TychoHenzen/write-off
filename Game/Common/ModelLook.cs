using Godot;

namespace WriteOff.Game.Common;

/// <summary>A model as loaded: its mesh, and its skin, or null to wear the material of what it stands for.</summary>
public sealed record ModelLook(Mesh Mesh, Material? Skin);
