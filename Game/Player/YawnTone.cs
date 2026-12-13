using System;
using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// A placeholder yawn, made from a falling voiced tone and breath noise, for the time before a recorded one is
/// exported into the assets. Setting a stream on the yawn player in the scene replaces it.
/// </summary>
public static class YawnTone
{
    private const int MixRate = 22050;
    private const double Seconds = 1.8;
    private const double InhaleSeconds = 0.5;
    private const double StartHertz = 190;
    private const double EndHertz = 110;
    private const int Harmonics = 6;
    private const double Loudness = 0.55;
    private const double BreathShare = 0.45;
    private const double BreathSmoothing = 0.2;

    /// <summary>The yawn as a mono 16-bit stream.</summary>
    public static AudioStreamWav Build()
    {
        var samples = Samples();
        var bytes = new byte[samples.Length * sizeof(short)];
        Buffer.BlockCopy(samples, 0, bytes, 0, bytes.Length);
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = MixRate, Data = bytes };
    }

    private static short[] Samples()
    {
        var samples = new short[(int)(Seconds * MixRate)];
        var phase = 0.0;
        var breath = 0.0;
        var noise = 1u;
        for (var i = 0; i < samples.Length; i++)
        {
            var at = i / (double)MixRate;
            phase += Math.Tau * Mathf.Lerp(StartHertz, EndHertz, at / Seconds) / MixRate;
            noise = unchecked((noise * 1664525u) + 1013904223u);
            breath += ((noise / (double)uint.MaxValue * 2) - 1 - breath) * BreathSmoothing;
            var sample = (Voice(phase) * (1 - BreathShare)) + (breath * BreathShare);
            samples[i] = (short)(sample * Envelope(at) * Loudness * short.MaxValue);
        }

        return samples;
    }

    private static double Voice(double phase)
    {
        var sum = 0.0;
        for (var harmonic = 1; harmonic <= Harmonics; harmonic++)
        {
            sum += Math.Sin(phase * harmonic) / harmonic;
        }

        return sum / 2;
    }

    // The yawn swells in over the breath in, holds for a moment and then fades out on the sigh.
    private static double Envelope(double at)
    {
        var rise = Math.Min(at / InhaleSeconds, 1);
        var fall = Math.Min((Seconds - at) / (Seconds - InhaleSeconds), 1);
        return Math.Min(rise * rise, fall * fall);
    }
}
