namespace WriteOff.Core.Feedback;

/// <summary>The machine and engine a report came from, so a bug can be matched to the setup that shows it.</summary>
public sealed record MachineInfo
{
    /// <summary>The engine's version string, such as <c>4.7.1.stable.mono</c>.</summary>
    public required string Engine { get; init; }

    /// <summary>The operating system's name and version.</summary>
    public required string Os { get; init; }

    /// <summary>The video adapter and the rendering driver it runs on.</summary>
    public required string Renderer { get; init; }

    /// <summary>The visible width of the game's viewport, in pixels.</summary>
    public required int Width { get; init; }

    /// <summary>The visible height of the game's viewport, in pixels.</summary>
    public required int Height { get; init; }

    /// <summary>The frame rate when the report was taken, in frames per second.</summary>
    public required double FramesPerSecond { get; init; }
}
