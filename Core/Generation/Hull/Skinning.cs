namespace WriteOff.Core.Generation.Hull;

/// <summary>What the pieces of a ship's skin share while they are added: the draft, the plan and the shape.</summary>
internal sealed record Skinning(ShipDraft Draft, HullPlan Plan, SkinProfile Profile)
{
    public SkinTunables Skin => Plan.Maker.Skin;

    public static Skinning For(ShipDraft draft, HullPlan plan) => new(draft, plan, ProfileOf(plan));

    /// <summary>The ring of the section round <paramref name="room"/> at <paramref name="z"/>.</summary>
    public Station Ring(Room room, float z) => Profile.Section(Cross.Of(room, Plan), z);

    private static SkinProfile ProfileOf(HullPlan plan) => plan.Stats.Maker == ShipMaker.HalvorsenYards
        ? new SlabProfile(plan.Maker.Skin)
        : new TubeProfile(plan.Maker.Skin);
}
