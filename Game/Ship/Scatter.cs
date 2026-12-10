using System;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Shares between 0 and 1 that look random but come from where a part sits, so the same ship looks the same every
/// time it is built, and two cables of it look different.
/// </summary>
internal readonly record struct Scatter(uint Seed)
{
    private const float Millimetres = 1000;
    private const uint ShareBits = 0xFFFF;
    private const float ShareSpan = 0x10000;

    public static Scatter Of(Vector3 at) => new(Mix(Mix(Mix(0, Whole(at.X)), Whole(at.Y)), Whole(at.Z)));

    /// <summary>The share for the <paramref name="index"/>th thing of the kind <paramref name="salt"/> names.</summary>
    public float Share(int index, int salt) => (Mix(Mix(this.Seed, (uint)index), (uint)salt) & ShareBits) / ShareSpan;

    private static uint Whole(float metres) => unchecked((uint)(int)MathF.Round(metres * Millimetres));

    // The finishing steps of MurmurHash3, which spread every bit of the input over the whole word.
    private static uint Mix(uint hash, uint value)
    {
        var mixed = unchecked((hash ^ value) * 0x9E3779B1u);
        mixed ^= mixed >> 15;
        mixed = unchecked(mixed * 0x85EBCA77u);
        return mixed ^ (mixed >> 13);
    }
}
