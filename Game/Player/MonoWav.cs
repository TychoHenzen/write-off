using System;
using Godot;

namespace WriteOff.Game.Player;

/// <summary>Turns the samples of a placeholder sound into a stream Godot plays.</summary>
internal static class MonoWav
{
    /// <summary>Samples per second of every placeholder sound.</summary>
    public const int MixRate = 22050;

    /// <summary><paramref name="samples"/> as a mono 16-bit stream.</summary>
    public static AudioStreamWav From(short[] samples)
    {
        var bytes = new byte[samples.Length * sizeof(short)];
        Buffer.BlockCopy(samples, 0, bytes, 0, bytes.Length);
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = MixRate, Data = bytes };
    }
}
