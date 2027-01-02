using Godot;

namespace WriteOff.Game.Hud;

/// <summary>A visible action on a station page and whether the player can use it.</summary>
public readonly record struct PageAction(StringName Action, string Label, bool Enabled = true);
