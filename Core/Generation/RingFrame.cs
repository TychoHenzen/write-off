using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>One ring of a room: a floor beam, a post on each side and a roof beam, at one place along Z.</summary>
internal readonly record struct RingFrame(Room Room, int Number)
{
    public float Z => this.Room.Fore + (this.Room.FrameSize / 2)
        + ((this.Room.Aft - this.Room.Fore - this.Room.FrameSize) * this.Number / this.Room.Shape.Bays);

    public string Floor => Id("floor");

    public string Roof => Id("roof");

    public bool IsFirst => this.Number == 0;

    public bool IsLast => this.Number == this.Room.Shape.Bays;

    /// <summary>The post on the side <paramref name="side"/> points to: -1 port, 1 starboard.</summary>
    public string Post(int side) => Id(ShipSides.Name(side));

    /// <summary>
    /// The box from one corner of the ring's cross-section to the other, as thick as a frame, with X counted from the
    /// room's own middle line.
    /// </summary>
    public Box Across(Vector2 from, Vector2 to)
    {
        var half = this.Room.FrameSize / 2;
        var middle = new Vector3(this.Room.Across, 0, Z);
        return Box.Around(
        [
            middle + new Vector3(from, -half),
            middle + new Vector3(to, half),
        ]);
    }

    private string Id(string part) => string.Concat(this.Room.Id, "-ring", this.Number.ToString(null, null), "-", part);
}
