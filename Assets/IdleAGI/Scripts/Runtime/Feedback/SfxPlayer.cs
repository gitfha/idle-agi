using UnityEngine;

namespace IdleAGI.Runtime.Feedback
{
    public enum Sfx
    {
        Tap,
        Purchase,
        EraReached,
        Upgrade,
    }

    /// <summary>
    /// Plays one-shot sound effects on a small pool of voices, so rapid taps overlap instead of
    /// cutting each other off, each with its own pitch variation.
    /// </summary>
    public sealed class SfxPlayer
    {
        private const int VoiceCount = 6;

        // Fast tapping should not machine-gun: tap sounds closer together than this are skipped.
        private const float MinSecondsBetweenTaps = 0.06f;

        private readonly AudioSource[] _voices = new AudioSource[VoiceCount];
        private readonly AudioClip _tap;
        private readonly AudioClip _purchase;
        private readonly AudioClip _era;
        private readonly AudioClip _upgrade;
        private int _nextVoice;
        private float _lastTapTime = float.NegativeInfinity;

        public SfxPlayer(GameObject host)
        {
            for (int i = 0; i < VoiceCount; i++)
            {
                AudioSource voice = host.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0f;
                _voices[i] = voice;
            }

            _tap = SfxSynth.Bloop();
            _purchase = SfxSynth.Chirp();
            _era = SfxSynth.Fanfare();
            _upgrade = SfxSynth.Sparkle();
        }

        public bool Enabled { get; set; } = true;

        public void Play(Sfx sfx)
        {
            if (!Enabled)
            {
                return;
            }

            if (sfx == Sfx.Tap)
            {
                float now = Time.unscaledTime;
                if (now - _lastTapTime < MinSecondsBetweenTaps)
                {
                    return;
                }

                _lastTapTime = now;
            }

            AudioSource voice = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % VoiceCount;

            switch (sfx)
            {
                case Sfx.Tap:
                    voice.clip = _tap;
                    voice.pitch = Random.Range(0.97f, 1.03f);
                    break;
                case Sfx.Upgrade:
                    voice.clip = _upgrade;
                    voice.pitch = 1f;
                    break;
                case Sfx.Purchase:
                    voice.clip = _purchase;
                    voice.pitch = 1f;
                    break;
                default:
                    voice.clip = _era;
                    voice.pitch = 1f;
                    break;
            }

            voice.Play();
        }
    }
}
