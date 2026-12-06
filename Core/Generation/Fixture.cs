using System.Numerics;

namespace WriteOff.Core.Generation;

/// <summary>One thing in one room, counted from 0 among that room's things.</summary>
internal readonly record struct Fixture(Room Room, PropTunables Prop, int At)
{
    public string Id => string.Concat(this.Room.Id, "-", this.Prop.Look, "-", this.At.ToString(null, null));

    /// <summary>Where its middle goes: standing at deck level, in the room or behind its rear wall.</summary>
    public Vector3 Center(HullPlan plan)
    {
        var length = this.Room.Aft - this.Room.Fore;
        var along = this.Prop.Mount == PropMount.Stern
            ? this.Room.Aft + plan.Thickness + (this.Prop.Size.Z / 2)
            : this.Room.Fore + (this.Prop.Along * length);
        return new Vector3(this.Prop.X, plan.DeckLevel + (this.Prop.Size.Y / 2), along);
    }
}
