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
    private FeedbackCapture(FeedbackScene scene, Image? screenshot)
    {
        Scene = scene;
        Screenshot = screenshot;
    }

    public FeedbackScene Scene { get; }

    /// <summary>The last frame the bay's viewport drew, or null when the renderer gave none.</summary>
    public Image? Screenshot { get; }

    /// <summary>This capture's scene with <paramref name="image"/> as its last frame.</summary>
    public FeedbackCapture WithScreenshot(Image image) => new(Scene, image);

    /// <summary>Reads the clock, the engine, the bay's viewport and last frame, the player and the ship now.</summary>
    public static FeedbackCapture Take(BreakingBay bay)
    {
        var viewport = bay.GetViewport();
        var scene = new FeedbackScene
        {
            Taken = DateTimeOffset.UtcNow,
            Machine = MachineOf(viewport),
            Player = PlayerOf(bay.Player),
            Ship = ShipOf(bay),
        };
        return new FeedbackCapture(scene, LastFrame(viewport));
    }

    // ASSUMPTION: a headless run has no renderer to read a frame back from, so it takes none.
    private static Image? LastFrame(Viewport viewport) =>
        DisplayServer.GetName() == "headless" ? null : viewport.GetTexture().GetImage();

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
        var pieces = bay.Ship.Bodies.Free.All;
        var shown = bay.Ship.Shown;
        return new ShipState
        {
            Docked = bay.Berth.Fitting.Docked?.Named,
            Parts = shown ? bay.Ship.Graph.Parts.Count : 0,
            Joints = shown ? bay.Ship.Graph.Joints.Count : 0,
            FreePieces = pieces.Count,
            AwakePieces = pieces.Count(body => !body.Sleeping),
            AwakeCap = bay.Budget.InForce.Cap,
        };
    }
}
