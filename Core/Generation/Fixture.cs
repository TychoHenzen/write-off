using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>One thing in one room, counted from 0 among the things of the room's kit.</summary>
internal readonly record struct Fixture(Room Room, PropTunables Prop, int At)
{
    // The row of noise points this roll reads, apart from every other seeded roll: the point (room, row, thing).
    private const int Row = 4;

    public string Id => string.Concat(this.Room.Id, "-", this.Prop.Look, "-", this.At.ToString(null, null));

    /// <summary>Where the kit puts it: standing at deck level, in the room or behind its rear wall.</summary>
    public Box Home(HullPlan plan)
    {
        var along = this.Prop.Mount == PropMount.Stern
            ? this.Room.Aft + plan.Thickness + (this.Prop.Size.Z / 2)
            : this.Room.Fore + (this.Prop.Along * (this.Room.Aft - this.Room.Fore));
        var across = this.Room.Across + this.Prop.X;
        return new Box(new Vector3(across, plan.DeckLevel + (this.Prop.Size.Y / 2), along), this.Prop.Size);
    }

    /// <summary>
    /// Where this ship has it: a thing on the deck moves along its room from its kit's place, by its own seeded amount,
    /// as far as <paramref name="around"/> and the tunables allow. A thing bolted to the stern stays.
    /// </summary>
    public Box Stand(HullPlan plan, IEnumerable<Box> around)
    {
        var home = Home(plan);
        if (this.Prop.Mount == PropMount.Stern)
        {
            return home;
        }

        var leeway = Leeway.Within(home, this.Room, plan.Tunables.SuitWidth).ClearOf(home, around);
        var from = MathF.Max(leeway.From, home.Center.Z - plan.Tunables.FurnitureMove);
        var to = MathF.Min(leeway.To, home.Center.Z + plan.Tunables.FurnitureMove);
        var share = (ValueNoise.At(new Vector3(this.Room.Index, Row, this.At), plan.Seed) + 1) / 2;
        return home with { Center = home.Center with { Z = from + (share * (to - from)) } };
    }
}
