using System.Runtime.InteropServices;
using Raylib_cs;

namespace Snake.Audio;

public sealed class SoundSynth
{
    private const int SampleRate = 44100;
    private const int SampleSizeBits = 16;
    private const int Channels = 1;

    private enum WaveKind
    {
        Sine,
        Square,
        Triangle
    }

    public Sound CreateTurnSound()
    {
        // Breve click/blip di sterzata (65 ms)
        short[] pcm = RenderToneSegment(
            durationSec: 0.065f,
            startFreq: 340f,
            endFreq: 210f,
            amplitude: 0.22f,
            kind: WaveKind.Triangle
        );
        return PcmToSound(pcm);
    }

    public Sound CreateEatSound(float pitchMultiplier = 1.0f)
    {
        float p = Math.Clamp(pitchMultiplier, 0.8f, 2.2f);

        // Piccolo arpeggio ascendente a due note (totale ~160 ms)
        short[] note1 = RenderToneSegment(
            durationSec: 0.075f,
            startFreq: 523.25f * p, // C5 scalato
            endFreq: 587.33f * p,   // D5 scalato
            amplitude: 0.28f,
            kind: WaveKind.Square
        );

        short[] note2 = RenderToneSegment(
            durationSec: 0.095f,
            startFreq: 783.99f * p, // G5 scalato
            endFreq: 1046.50f * p,  // C6 scalato
            amplitude: 0.28f,
            kind: WaveKind.Triangle
        );

        short[] combined = new short[note1.Length + note2.Length];
        Buffer.BlockCopy(note1, 0, combined, 0, note1.Length * sizeof(short));
        Buffer.BlockCopy(note2, 0, combined, note1.Length * sizeof(short), note2.Length * sizeof(short));

        return PcmToSound(combined);
    }

    public Sound CreateGameOverSound()
    {
        // Discesa d'impatto (420 ms)
        short[] sweep = RenderToneSegment(
            durationSec: 0.42f,
            startFreq: 260f,
            endFreq: 65f,
            amplitude: 0.34f,
            kind: WaveKind.Square
        );

        // Aggiunge un leggero rumore bianco iniziale per l'urto
        var rng = new Random(42);
        int noiseSamples = Math.Min(sweep.Length, (int)(SampleRate * 0.12f));
        for (int i = 0; i < noiseSamples; i++)
        {
            float env = 1f - (i / (float)noiseSamples);
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f * env;
            int mixed = sweep[i] + (int)(noise * short.MaxValue);
            sweep[i] = (short)Math.Clamp(mixed, short.MinValue, short.MaxValue);
        }

        return PcmToSound(sweep);
    }

    private static short[] RenderToneSegment(
        float durationSec,
        float startFreq,
        float endFreq,
        float amplitude,
        WaveKind kind)
    {
        int totalSamples = Math.Max(1, (int)(SampleRate * durationSec));
        short[] samples = new short[totalSamples];

        double phase = 0.0;
        int attackSamples = Math.Max(1, (int)(totalSamples * 0.08f));
        int releaseSamples = Math.Max(1, (int)(totalSamples * 0.35f));

        for (int i = 0; i < totalSamples; i++)
        {
            float t = i / (float)totalSamples;
            float freq = startFreq + (endFreq - startFreq) * t;

            // Inviluppo rapido per evitare click indesiderati a inizio/fine onda
            float env = 1f;
            if (i < attackSamples)
                env = i / (float)attackSamples;
            else if (i > totalSamples - releaseSamples)
                env = Math.Max(0f, (totalSamples - i) / (float)releaseSamples);

            double sampleValue = kind switch
            {
                WaveKind.Sine => Math.Sin(phase * Math.PI * 2.0),
                WaveKind.Square => (phase % 1.0) < 0.5 ? 1.0 : -1.0,
                WaveKind.Triangle => 1.0 - 4.0 * Math.Abs(Math.Round(phase - 0.25) - (phase - 0.25)),
                _ => 0.0
            };

            double scaled = sampleValue * amplitude * env * short.MaxValue;
            samples[i] = (short)Math.Clamp(scaled, short.MinValue, short.MaxValue);

            phase += freq / SampleRate;
            if (phase >= 1024.0)
                phase -= 1024.0;
        }

        return samples;
    }

    private static unsafe Sound PcmToSound(short[] pcmSamples)
    {
        int byteLength = pcmSamples.Length * sizeof(short);
        IntPtr unmanagedBuffer = Marshal.AllocHGlobal(byteLength);

        try
        {
            Marshal.Copy(pcmSamples, 0, unmanagedBuffer, pcmSamples.Length);

            Wave wave = new()
            {
                FrameCount = (uint)pcmSamples.Length,
                SampleRate = SampleRate,
                SampleSize = SampleSizeBits,
                Channels = Channels,
                Data = unmanagedBuffer.ToPointer()
            };

            // LoadSoundFromWave duplica i dati audio interni di Raylib, quindi possiamo liberare il buffer non gestito
            return Raylib.LoadSoundFromWave(wave);
        }
        finally
        {
            Marshal.FreeHGlobal(unmanagedBuffer);
        }
    }
}