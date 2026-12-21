using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>One stretch of plating between two neighbouring rings of a room, counted from 0 at the front.</summary>
internal readonly record struct RoomBay(Room Room, int Number)
{
    public IReadOnlyList<RingFrame> Rings => [this.Room.Ring(this.Number), this.Room.Ring(this.Number + 1)];

    // The end bays run on to the walls; inner bays meet in the middle of the ring between them.
    public float From => this.Number == 0 ? this.Room.Fore : this.Room.Ring(this.Number).Z;

    public float To => this.Number + 1 == this.Room.Shape.Bays ? this.Room.Aft : this.Room.Ring(this.Number + 1).Z;

    /// <summary>Where along Z its middle is.</summary>
    public float Middle => (From + To) / 2;

    // ASSUMPTION: an airlock takes the starboard side of a crewed module's rear bay, because nothing says where on a
    // module it sits.
    /// <summary>Whether a starboard airlock takes this bay's side: the rear bay of a crewed module.</summary>
    public bool HasAirlock => this.Room.Module.HasAirlock && this.Number + 1 == this.Room.Shape.Bays;

    public string Id(string part) => string.Concat(this.Room.Id, "-", part, "-", this.Number.ToString(null, null));

    /// <summary>
    /// The box from one corner of the bay's cross-section to the other, as long as the bay, with X counted from the
    /// room's own middle line.
    /// </summary>
    public Box Along(Vector2 from, Vector2 to)
    {
        var middle = this.Room.Across * Vector3.UnitX;
        return Box.Around([middle + new Vector3(from, From), middle + new Vector3(to, To)]);
    }
}
