using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Where the evidence board checks put the player: over a part of the wreck, and before a card.</summary>
public static class BoardLooks
{
    private const float AboveTop = 0.6f;

    // A look straight down is parallel to the engine's up, which it warns it cannot turn to, so the eye stands a hand's
    // width off the vertical.
    private const float OffTheVertical = 0.1f;
    private const float FromCard = 2f;

    /// <summary>
    /// Floats the player just over the first part of the docked wreck that <paramref name="which"/> picks, looking down
    /// at it, so the crosshair rests on it up close from inside its room.
    /// </summary>
    public static async Task Over(BreakingBay bay, Func<Part, bool> which)
    {
        var bounds = bay.Ship.Graph.Parts.First(which).Shape.Bounds();
        var middle = bounds.Center.ToGodot();
        var above = new Vector3(0, (bounds.Size.Y / 2) + AboveTop, OffTheVertical);
        await BaySmoke.LookFrom(bay, middle + above, middle);
    }

    /// <summary>Floats the player a little way in front of the card of <paramref name="pin"/>, looking at it.</summary>
    public static async Task Before(BreakingBay bay, PinId pin)
    {
        var card = Card(bay, pin);
        bay.Player.GlobalPosition = card.GlobalPosition + (card.GlobalTransform.Basis.Z * FromCard);
        bay.Player.LookAt(card.GlobalPosition);
        await SmokeChecks.PhysicsFrames(bay.GetTree(), 2);
    }

    /// <summary>The solid card of <paramref name="pin"/> that the corkboard drew.</summary>
    public static PinBody Card(BreakingBay bay, PinId pin) =>
        bay.GetNode<CorkBoard>("CorkBoard").GetNode("Hang").GetChildren().OfType<PinBody>()
            .Single(card => card.Pin == pin);
}
