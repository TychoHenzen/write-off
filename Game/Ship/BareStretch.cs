using System;

namespace WriteOff.Game.Ship;

/// <summary>A stretch of a melted cable where the sheath is gone: its middle and half its length, in metres.</summary>
internal readonly record struct BareStretch(float Middle, float Half)
{
    /// <summary>How far <paramref name="at"/> lies outside the stretch, in metres, below 0 when inside it.</summary>
    public float Gap(float at) => MathF.Abs(at - this.Middle) - this.Half;
}
