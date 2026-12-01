using System.Globalization;

namespace WriteOff.Core.Feedback;

/// <summary>What the game was doing when the player opened the feedback form.</summary>
public sealed record FeedbackScene
{
    /// <summary>When the form opened. The caller reads the clock, since Core never does.</summary>
    public required DateTimeOffset Taken { get; init; }

    public required MachineInfo Machine { get; init; }

    public required PlayerState Player { get; init; }

    public required ShipState Ship { get; init; }

    /// <summary>The report's folder name: the UTC time taken, to the millisecond, so names sort by time.</summary>
    public string FolderName => Taken.UtcDateTime.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
}
