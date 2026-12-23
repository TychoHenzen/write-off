namespace WriteOff.Core.Ships;

/// <summary>Which way the front of a part with one looks, such as a breaker's lever and panel.</summary>
public enum PartFront
{
    /// <summary>Into the room: toward the ship's middle line, as a thing set against a side wall faces.</summary>
    Room,

    /// <summary>Toward the stern, as a thing set on the wall behind a doorway faces.</summary>
    Aft,

    /// <summary>Away from the middle line, as a thing clamped to the outside of a side plate faces.</summary>
    Outward,
}
