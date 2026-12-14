using System;
using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// A placeholder breath, made from moving air: a swell in, a softer and darker breath out, then a short rest. It loops,
/// for the time before a recorded one is exported into the assets. Setting a stream on the breathing player in the
/// scene replaces it.
/// </summary>
public static class BreathTone
{
    private const double InShare = 0.4;
    private const double OutShare = 0.45;
    private const double InBrightness = 0.25;
    private const double OutBrightness = 0.1;
    private const double OutLoudness = 0.75;
    private const double Loudness = 0.6;

    /// <summary>One breath that lasts <paramref name="seconds"/>, as a looping stream.</summary>
    public static AudioStreamWav Build(double seconds)
    {
        var samples = Samples((int)(seconds * MonoWav.MixRate));
        var stream = MonoWav.From(samples);
        stream.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        stream.LoopEnd = samples.Length;
        return stream;
    }

    private static short[] Samples(int count)
    {
        var samples = new short[count];
        var air = new AirNoise();
        for (var i = 0; i < count; i++)
        {
            var share = i / (double)count;
            var brightness = share < InShare ? InBrightness : OutBrightness;
            samples[i] = (short)(air.Next(brightness) * Swell(share) * Loudness * short.MaxValue);
        }

        return samples;
    }

    // How loud the air is at a share of the way through the breath: up and down on the way in, the same but softer on
    // the way out, and silent until the next one.
    private static double Swell(double share)
    {
        if (share < InShare)
        {
            return Math.Sin(Math.PI * share / InShare);
        }

        return share < InShare + OutShare ? Math.Sin(Math.PI * (share - InShare) / OutShare) * OutLoudness : 0;
    }
}
