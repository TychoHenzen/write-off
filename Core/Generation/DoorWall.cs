namespace WriteOff.Core.Generation;

/// <summary>The wall between two neighbouring rooms. <c>Number</c> counts it from 1 behind the first room.</summary>
internal readonly record struct DoorWall(HullPlan Plan, int Number)
{
    public Room Front => this.Plan.Rooms[this.Number - 1];

    public Room Rear => this.Plan.Rooms[this.Number];

    /// <summary>How far from the middle line the wall reaches: past the wider room's hull plates.</summary>
    public float Half => MathF.Max(Front.Outer, Rear.Outer) + this.Plan.Thickness;

    public float Top => MathF.Max(Front.RoofTop, Rear.RoofTop) + this.Plan.Thickness;

    public string Id(string part) => Name(this.Number, part);

    public static string Name(int number, string part) => string.Concat("wall", number.ToString(null, null), "-", part);
}
