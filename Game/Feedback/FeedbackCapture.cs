using System;
using System.Linq;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Feedback;

/// <summary>The scene as it was when the player opened the form, taken before they start typing.</summary>
public sealed class FeedbackCapture
{
    private FeedbackCapture(FeedbackScene scene) => Scene = scene;

    public FeedbackScene Scene { get; }

    /// <summary>Reads the clock, the engine, the bay's viewport, the player and the ship now.</summary>
    public static FeedbackCapture Take(BreakingBay bay)
    {
        var scene = new FeedbackScene
        {
            Taken = DateTimeOffset.UtcNow,
            Machine = MachineOf(bay.GetViewport()),
            Player = PlayerOf(bay.Player),
            Ship = ShipOf(bay),
        };
        return new FeedbackCapture(scene);
    }

    private static MachineInfo MachineOf(Viewport viewport)
    {
        var size = viewport.GetVisibleRect().Size;
        return new MachineInfo
        {
            Engine = Engine.GetVersionInfo()["string"].AsString(),
            Os = $"{OS.GetName()} {OS.GetVersion()}",
            Renderer = $"{RenderingServer.GetVideoAdapterName()} ({RenderingServer.GetCurrentRenderingDriverName()})",
            Width = (int)size.X,
            Height = (int)size.Y,
            FramesPerSecond = Engine.GetFramesPerSecond(),
        };
    }

    private static PlayerState PlayerOf(EvaPlayer player) =>
        new PlayerState
        {
            Position = player.GlobalPosition.ToNumerics(),
            Velocity = player.Velocity.ToNumerics(),
            // Godot looks down -Z, so the player faces the opposite of their basis's Z axis.
            Facing = (-player.GlobalBasis.Z).ToNumerics(),
            Tool = player.Tools.Readout,
        };

    private static ShipState ShipOf(BreakingBay bay)
    {
        var pieces = bay.Ship.Bodies.Pieces().ToList();
        return new ShipState
        {
            Parts = bay.Ship.Graph.Parts.Count,
            Joints = bay.Ship.Graph.Joints.Count,
            FreePieces = pieces.Count,
            AwakePieces = pieces.Count(body => !body.Sleeping),
            AwakeCap = bay.Budget.InForce.Cap,
        };
    }
}
