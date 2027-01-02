namespace WriteOff.Game.Hud;

/// <summary>One station item with its name separated from the values and consequences the player compares.</summary>
public readonly record struct PageCard(string Heading, string Details, bool Selected = false);
