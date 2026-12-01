using System;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Feedback;

/// <summary>The scene as it was when the player opened the form, taken before they start typing.</summary>
public sealed class FeedbackCapture
{
    private FeedbackCapture(FeedbackScene scene) => Scene = scene;

    public FeedbackScene Scene { get; }

    /// <summary>Reads the clock, the engine and the bay's viewport now.</summary>
    public static FeedbackCapture Take(BreakingBay bay)
    {
        var scene = new FeedbackScene { Taken = DateTimeOffset.UtcNow, Machine = MachineOf(bay.GetViewport()) };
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
}
