using UnityEngine;

namespace BrickChill
{
    public class LoFiAudioEngine : MonoBehaviour
    {
        public static LoFiAudioEngine Instance { get; private set; }

        public bool IsMusicPlaying { get; private set; } = true;
        public bool IsRainEnabled { get; private set; } = true;

        private const int SampleRate = 22050;

        private AudioSource _musicSource;
        private AudioSource _rainSource;
        private AudioSource _sfxSource;

        private AudioClip _snapClip;
        private AudioClip _detachClip;
        private AudioClip _clackClip;
        private AudioClip _bagOpenClip;
        private AudioClip _pageFlipClip;
        private AudioClip _completeClip;

        public static LoFiAudioEngine EnsureExists()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("LoFiAudioEngine");
            Instance = go.AddComponent<LoFiAudioEngine>();
            Instance.BuildAudio();
            return Instance;
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        private void BuildAudio()
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.volume = 0.42f;
            _musicSource.clip = GenerateLoFiTrack();
            _musicSource.Play();

            _rainSource = gameObject.AddComponent<AudioSource>();
            _rainSource.loop = true;
            _rainSource.volume = 0.14f;
            _rainSource.clip = GenerateRainLoop();
            _rainSource.Play();

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.volume = 0.85f;

            _snapClip = GenerateSnapClip();
            _detachClip = GenerateDetachClip();
            _clackClip = GenerateClackClip();
            _bagOpenClip = GenerateBagOpenClip();
            _pageFlipClip = GeneratePageFlipClip();
            _completeClip = GenerateCompleteChimeClip();
        }

        public void ToggleMusic()
        {
            IsMusicPlaying = !IsMusicPlaying;
            if (_musicSource == null) return;
            if (IsMusicPlaying) _musicSource.UnPause();
            else _musicSource.Pause();
        }

        public void ToggleRain()
        {
            IsRainEnabled = !IsRainEnabled;
            if (_rainSource != null)
                _rainSource.mute = !IsRainEnabled;
        }

        public void PlayBrickSnap()
        {
            if (_sfxSource == null || _snapClip == null) return;
            _sfxSource.pitch = Random.Range(0.95f, 1.06f);
            _sfxSource.PlayOneShot(_snapClip, 0.78f);
        }

        public void PlayBrickDetach()
        {
            if (_sfxSource == null || _detachClip == null) return;
            _sfxSource.pitch = Random.Range(0.94f, 1.08f);
            _sfxSource.PlayOneShot(_detachClip, 0.65f);
        }

        public void PlayBrickClack(float volumeScale = 0.5f)
        {
            if (_sfxSource == null || _clackClip == null) return;
            _sfxSource.pitch = Random.Range(0.86f, 1.15f);
            _sfxSource.PlayOneShot(_clackClip, Mathf.Clamp01(volumeScale) * 0.65f);
        }

        public void PlayBagOpen()
        {
            if (_sfxSource == null || _bagOpenClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_bagOpenClip, 0.85f);
        }

        public void PlayPageFlip()
        {
            if (_sfxSource == null || _pageFlipClip == null) return;
            _sfxSource.pitch = Random.Range(0.95f, 1.05f);
            _sfxSource.PlayOneShot(_pageFlipClip, 0.55f);
        }

        public void PlayCompleteChime()
        {
            if (_sfxSource == null || _completeClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_completeClip, 0.7f);
        }

        private AudioClip GenerateLoFiTrack()
        {
            // 4 bars at 72 BPM -> 16 beats -> 13.333 seconds seamless loop
            float bpm = 72f;
            float beatSec = 60f / bpm;
            float barSec = beatSec * 4f;
            float totalSec = barSec * 4f;
            int totalSamples = Mathf.RoundToInt(totalSec * SampleRate);
            float[] data = new float[totalSamples];

            // Fmaj7 -> Em7 -> Dm9 -> Cmaj7 (in Hz)
            float[][] chords =
            {
                new[] { 174.61f, 220.00f, 261.63f, 329.63f }, // Fmaj7
                new[] { 164.81f, 196.00f, 246.94f, 293.66f }, // Em7
                new[] { 146.83f, 174.61f, 220.00f, 329.63f }, // Dm9
                new[] { 130.81f, 164.81f, 196.00f, 246.94f }  // Cmaj7
            };

            var rng = new System.Random(42);
            float lpState = 0f;
            float lpAlpha = 0.085f; // warm lo-fi low-pass cutoff

            for (int i = 0; i < totalSamples; i++)
            {
                float t = i / (float)SampleRate;
                int bar = Mathf.Min(3, Mathf.FloorToInt(t / barSec));
                float barT = t - bar * barSec;
                float beat = barT / beatSec;

                // Subtle tape wow/flutter
                float wow = 1f + Mathf.Sin(t * 2.1f) * 0.0022f;

                // Rhodes-style warm electric piano chord
                float chordEnv = Mathf.Clamp01(barT / 0.045f) * Mathf.Exp(-barT * 0.48f);
                float padSample = 0f;
                float[] freqs = chords[bar];
                for (int n = 0; n < freqs.Length; n++)
                {
                    float f = freqs[n] * wow;
                    padSample += Mathf.Sin(2f * Mathf.PI * f * t) * 0.28f;
                    padSample += Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.06f * Mathf.Exp(-barT * 1.8f);
                }

                // Soft bass root note on beats 0 and 2.5
                float bassF = freqs[0] * 0.5f * wow;
                float bassBeatT = beat < 2.5f ? barT : (barT - 2.5f * beatSec);
                float bassEnv = Mathf.Clamp01(bassBeatT / 0.02f) * Mathf.Exp(-bassBeatT * 2.2f);
                float bassSample = Mathf.Sin(2f * Mathf.PI * bassF * t) * bassEnv * 0.34f;

                // Soft kick on beat 0 and beat 2.5
                float kickSample = 0f;
                float k0 = barT;
                if (k0 < 0.18f)
                {
                    float kf = Mathf.Lerp(115f, 44f, k0 / 0.18f);
                    kickSample += Mathf.Sin(2f * Mathf.PI * kf * k0) * Mathf.Exp(-k0 * 18f) * 0.45f;
                }
                if (beat >= 2.5f)
                {
                    float k2 = barT - 2.5f * beatSec;
                    if (k2 < 0.18f)
                    {
                        float kf = Mathf.Lerp(110f, 42f, k2 / 0.18f);
                        kickSample += Mathf.Sin(2f * Mathf.PI * kf * k2) * Mathf.Exp(-k2 * 18f) * 0.36f;
                    }
                }

                // Soft brushed snare on beats 1 and 3
                float snareSample = 0f;
                float sDist = Mathf.Min(Mathf.Abs(beat - 1f), Mathf.Abs(beat - 3f)) * beatSec;
                if (beat >= 1f && beat < 1.35f)
                {
                    float st = (beat - 1f) * beatSec;
                    snareSample = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-st * 22f) * 0.16f;
                }
                else if (beat >= 3f && beat < 3.35f)
                {
                    float st = (beat - 3f) * beatSec;
                    snareSample = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-st * 22f) * 0.16f;
                }

                // Brushed hi-hat eighth notes
                float eighthT = (beat * 2f - Mathf.Floor(beat * 2f)) * (beatSec * 0.5f);
                float hatSample = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-eighthT * 55f) * 0.045f;

                // Subtle vinyl crackle
                float crackle = rng.NextDouble() > 0.9985 ? ((float)rng.NextDouble() * 2f - 1f) * 0.12f : 0f;
                float hiss = ((float)rng.NextDouble() * 2f - 1f) * 0.008f;

                float rawMix = padSample * chordEnv + bassSample + kickSample + snareSample + hatSample;
                lpState += lpAlpha * (rawMix - lpState);

                // Crossfade loop ends smoothly over 40ms
                float fade = 1f;
                int fadeSamples = 1800;
                if (i < fadeSamples) fade = i / (float)fadeSamples;
                else if (i > totalSamples - fadeSamples) fade = (totalSamples - i) / (float)fadeSamples;

                data[i] = Mathf.Clamp((lpState * 0.95f + crackle + hiss) * fade, -0.95f, 0.95f);
            }

            var clip = AudioClip.Create("LoFi_Loop", totalSamples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateRainLoop()
        {
            int samples = SampleRate * 5;
            float[] data = new float[samples];
            var rng = new System.Random(101);
            float b0 = 0f, b1 = 0f, b2 = 0f;

            for (int i = 0; i < samples; i++)
            {
                float white = (float)rng.NextDouble() * 2f - 1f;
                b0 = 0.997f * b0 + white * 0.029f;
                b1 = 0.985f * b1 + white * 0.032f;
                b2 = 0.950f * b2 + white * 0.048f;
                float pink = (b0 + b1 + b2 + white * 0.05f) * 0.35f;

                float fade = 1f;
                int fadeLen = 2000;
                if (i < fadeLen) fade = i / (float)fadeLen;
                else if (i > samples - fadeLen) fade = (samples - i) / (float)fadeLen;

                data[i] = Mathf.Clamp(pink * fade, -0.8f, 0.8f);
            }

            var clip = AudioClip.Create("Rain_Loop", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateSnapClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.065f);
            float[] data = new float[samples];
            var rng = new System.Random(7);
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float click1 = Mathf.Sin(2f * Mathf.PI * 1250f * t) * Mathf.Exp(-t * 95f);
                float click2 = t > 0.012f
                    ? Mathf.Sin(2f * Mathf.PI * 2450f * (t - 0.012f)) * Mathf.Exp(-(t - 0.012f) * 140f)
                    : 0f;
                float snapNoise = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 160f) * 0.4f;
                data[i] = Mathf.Clamp((click1 * 0.65f + click2 * 0.8f + snapNoise), -1f, 1f);
            }
            var clip = AudioClip.Create("SFX_Snap", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateDetachClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.06f);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float f = Mathf.Lerp(780f, 1450f, t / 0.06f);
                data[i] = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 65f) * 0.6f;
            }
            var clip = AudioClip.Create("SFX_Detach", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateClackClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.045f);
            float[] data = new float[samples];
            var rng = new System.Random(19);
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float body = Mathf.Sin(2f * Mathf.PI * 1650f * t) * 0.5f +
                             Mathf.Sin(2f * Mathf.PI * 3100f * t) * 0.35f;
                float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
                data[i] = Mathf.Clamp((body + noise) * Mathf.Exp(-t * 110f), -1f, 1f);
            }
            var clip = AudioClip.Create("SFX_Clack", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateBagOpenClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.45f);
            float[] data = new float[samples];
            var rng = new System.Random(77);
            float prev = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float white = (float)rng.NextDouble() * 2f - 1f;
                // High-pass crinkle feel
                float hp = white - prev;
                prev = white * 0.85f;
                float burst = Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 28f)), 2f) * 0.7f + 0.3f;
                float env = Mathf.Clamp01(t / 0.03f) * Mathf.Exp(-t * 4.5f);
                data[i] = Mathf.Clamp(hp * burst * env * 0.9f, -1f, 1f);
            }
            var clip = AudioClip.Create("SFX_BagOpen", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GeneratePageFlipClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.16f);
            float[] data = new float[samples];
            var rng = new System.Random(55);
            float lp = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float white = (float)rng.NextDouble() * 2f - 1f;
                lp += 0.22f * (white - lp);
                float env = Mathf.Sin((t / 0.16f) * Mathf.PI);
                data[i] = Mathf.Clamp(lp * env * 0.65f, -1f, 1f);
            }
            var clip = AudioClip.Create("SFX_PageFlip", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateCompleteChimeClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 1.4f);
            float[] data = new float[samples];
            float[] notes = { 523.25f, 659.25f, 783.99f, 987.77f }; // C5, E5, G5, B5
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float sum = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float start = n * 0.11f;
                    if (t >= start)
                    {
                        float nt = t - start;
                        sum += Mathf.Sin(2f * Mathf.PI * notes[n] * nt) * Mathf.Exp(-nt * 3.2f) * 0.28f;
                    }
                }
                data[i] = Mathf.Clamp(sum, -1f, 1f);
            }
            var clip = AudioClip.Create("SFX_Complete", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
