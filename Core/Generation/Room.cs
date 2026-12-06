namespace WriteOff.Core.Generation;

/// <summary>One module of a generated ship as it is built: where it starts and ends, how wide and how tall.</summary>
internal sealed record Room
{
    public required int Index { get; init; }

    public required ShipModule Module { get; init; }

    public required ModuleTunables Shape { get; init; }

    public required float FrameSize { get; init; }

    /// <summary>Where its stretch of the ship's length starts along Z, walls included.</summary>
    public required float Start { get; init; }

    public required float End { get; init; }

    /// <summary>The face of its front wall that looks into it.</summary>
    public required float Fore { get; init; }

    /// <summary>The face of its rear wall that looks into it.</summary>
    public required float Aft { get; init; }

    public string Name => this.Module.Kind.ToString();

    public string Id => string.Concat(Name.ToLowerInvariant(), (this.Index + 1).ToString(null, null));

    /// <summary>How far from the middle line the inner faces of the posts stand.</summary>
    public float Inner => (this.Shape.Width - this.FrameSize) / 2;

    /// <summary>How far from the middle line the outer faces of the posts stand.</summary>
    public float Outer => (this.Shape.Width + this.FrameSize) / 2;

    public float RoofBottom => this.Shape.Roof - (this.FrameSize / 2);

    public float RoofTop => this.Shape.Roof + (this.FrameSize / 2);

    public IReadOnlyList<RingFrame> Rings =>
        Enumerable.Range(0, this.Shape.Bays + 1).Select(Ring).ToList();

    public IReadOnlyList<RoomBay> Bays =>
        Enumerable.Range(0, this.Shape.Bays).Select(at => new RoomBay(this, at)).ToList();

    /// <summary>The bay halfway along the room, or just behind halfway when it has an even number.</summary>
    public RoomBay MiddleBay => new(this, this.Shape.Bays / 2);

    public RingFrame Ring(int number) => new(this, number);
}
