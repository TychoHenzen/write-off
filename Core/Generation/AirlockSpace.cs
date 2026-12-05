namespace WriteOff.Core.Generation;

/// <summary>Where a crewed room's airlock stands: out from its starboard side, along its rear bay.</summary>
internal readonly record struct AirlockSpace(HullPlan Plan, RoomBay Bay)
{
    public float Inboard => this.Bay.Room.Outer;

    public float Outboard => Inboard + this.Plan.Tunables.Airlock.Depth;

    public float Top => this.Plan.DeckLevel + this.Plan.Tunables.Airlock.Height;

    /// <summary>The underside of the airlock's ceiling.</summary>
    public float Ceiling => Top - this.Plan.Thickness;

    public string Id(string part) => this.Bay.Id($"airlock-{part}");
}
