namespace WriteOff.Core.Generation;

/// <summary>
/// One module of a generated ship as it is built: where it starts and ends, how wide and how tall, and for a pod how
/// far beside the spine it stands.
/// </summary>
internal sealed record Room
{
    /// <summary>Its position among the ship's rooms, the spine's front to back and then the pods.</summary>
    public required int Index { get; init; }

    /// <summary>The number in its id.</summary>
    public required int Number { get; init; }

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

    /// <summary>How far to starboard of the ship's middle line its own middle line runs: 0 on the spine.</summary>
    public float Across { get; init; }

    public bool OnSpine => this.Across == 0;

    public string Name => OnSpine ? this.Module.Kind.ToString() : $"{this.Module.Kind} pod";

    public string Id => string.Concat(
        this.Module.Kind.ToString().ToLowerInvariant(),
        OnSpine ? "" : "pod",
        this.Number.ToString(null, null));

    /// <summary>The part its stern machinery is bolted to.</summary>
    public string RearWall => OnSpine ? Walls.Stern : $"{Id}-aft-wall";

    /// <summary>How far from its middle line the inner faces of the posts stand.</summary>
    public float Inner => (this.Shape.Width - this.FrameSize) / 2;

    /// <summary>How far from its middle line the outer faces of the posts stand.</summary>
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
