using System;
using UnityEngine;

namespace IdleAGI.Runtime.Feedback
{
    /// <summary>
    /// Generates small chiptune-style sound effects in code (GDD: Audio). Placeholders until the
    /// composer's sounds arrive; they also keep the repo free of binary audio for now.
    /// </summary>
    public static class SfxSynth
    {
        private const int SampleRate = 44100;

        private enum Wave
        {
            Sine,
            Square,
            Triangle,
        }

        /// <summary>Soft "bloop": a short sine sweeping downwards.</summary>
        public static AudioClip Bloop()
        {
            // A soft, low "tok": short, quiet, a gentle attack and a faint octave for body.
            // Kept unobtrusive on purpose: it plays on every tap.
            const float length = 0.045f;
            return Render("sfx_tap", length, t =>
            {
                float body = Sweep(Wave.Sine, 360f, 300f, t, length);
                float overtone = Sweep(Wave.Sine, 720f, 600f, t, length) * 0.25f;
                return (body + overtone) * SoftDecay(t, length) * 0.22f;
            });
        }

        /// <summary>Bright two-note sparkle for an upgrade (G5 then D6), softer than the era fanfare.</summary>
        public static AudioClip Sparkle()
        {
            const float note = 0.07f;
            return Render("sfx_upgrade", note * 2f + 0.08f, t =>
            {
                float freq = t < note ? 783.99f : 1174.66f;
                float local = t < note ? t : t - note;
                float length = t < note ? note : note + 0.08f;
                return Osc(Wave.Triangle, freq, local) * Decay(local, length) * 0.35f;
            });
        }

        /// <summary>Cash-register-ish chirp: two quick square notes.</summary>
        public static AudioClip Chirp()
        {
            const float note = 0.045f;
            return Render("sfx_buy", note * 2f, t =>
            {
                float freq = t < note ? 660f : 990f;
                float local = t < note ? t : t - note;
                return Osc(Wave.Square, freq, local) * Decay(local, note) * 0.18f;
            });
        }

        /// <summary>Rising arpeggio for reaching a new era (C5 E5 G5 C6).</summary>
        public static AudioClip Fanfare()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            const float step = 0.09f;
            return Render("sfx_era", step * notes.Length + 0.15f, t =>
            {
                int index = Math.Min((int)(t / step), notes.Length - 1);
                float local = t - index * step;
                float length = index == notes.Length - 1 ? step + 0.15f : step;
                return Osc(Wave.Triangle, notes[index], local) * Decay(local, length) * 0.45f;
            });
        }

        private static AudioClip Render(string name, float seconds, Func<float, float> sample)
        {
            int count = Mathf.CeilToInt(seconds * SampleRate);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                data[i] = Mathf.Clamp(sample(i / (float)SampleRate), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Osc(Wave wave, float frequency, float t)
        {
            float phase = frequency * t % 1f;
            switch (wave)
            {
                case Wave.Square:
                    return phase < 0.5f ? 1f : -1f;
                case Wave.Triangle:
                    return 1f - 4f * Mathf.Abs(phase - 0.5f);
                default:
                    return Mathf.Sin(2f * Mathf.PI * phase);
            }
        }

        // Exponential frequency sweep with continuous phase (integral of the instantaneous frequency).
        private static float Sweep(Wave wave, float from, float to, float t, float duration)
        {
            float k = Mathf.Log(to / from) / duration;
            float phase = from * (Mathf.Exp(k * t) - 1f) / k;
            return Osc(wave, 1f, phase);
        }

        // Slower attack than Decay, so the tap sound has no sharp click at the start.
        private static float SoftDecay(float t, float duration)
        {
            float attack = Mathf.Clamp01(t / 0.008f);
            float release = Mathf.Clamp01(1f - t / duration);
            return attack * release * release * release;
        }

        // Fast attack, exponential decay, reaching ~0 at the end so clips never click.
        private static float Decay(float t, float duration)
        {
            float attack = Mathf.Clamp01(t / 0.004f);
            float release = Mathf.Clamp01(1f - t / duration);
            return attack * release * release;
        }
    }
}
