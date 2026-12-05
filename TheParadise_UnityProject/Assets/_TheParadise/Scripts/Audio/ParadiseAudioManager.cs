using System.Collections;
using UnityEngine;

namespace TheParadise.Audio
{
    /// <summary>
    /// Centralized audio engine for THE PARADISE:
    /// - Heroic Action & Orchestral Thriller BGM (loads Resources/Audio/TheParadise_HeroicTheme or procedural fallback)
    /// - Hindi Voiceover playback with automatic BGM volume ducking
    /// - Zero-dependency procedural SFX for UI taps, checkpoints, and alerts
    /// </summary>
    public class ParadiseAudioManager : MonoBehaviour
    {
        public static ParadiseAudioManager Instance { get; private set; }

        [Header("Volume Settings")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float voiceVolume = 1.0f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.80f;

        private AudioSource _bgmSource;
        private AudioSource _voSource;
        private AudioSource _sfxSource;
        private AudioClip _uiClickClip;
        private AudioClip _checkpointClip;
        private Coroutine _duckCoroutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.volume = musicVolume;

            _voSource = gameObject.AddComponent<AudioSource>();
            _voSource.loop = false;
            _voSource.playOnAwake = false;
            _voSource.volume = voiceVolume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = sfxVolume;

            _uiClickClip = CreateToneClip("SFX_UIClick", 680f, 0.06f, 0.25f);
            _checkpointClip = CreateChordClip("SFX_Checkpoint", new[] { 523.25f, 659.25f, 783.99f }, 0.35f, 0.35f);
        }

        private void Start()
        {
            StartBackgroundMusic();
        }

        public void StartBackgroundMusic()
        {
            AudioClip theme = Resources.Load<AudioClip>("Audio/TheParadise_HeroicTheme");
            if (theme == null)
            {
                // Built-in low heroic orchestral pulse fallback so audio is always active
                theme = CreateHeroicPulseFallback();
            }

            _bgmSource.clip = theme;
            _bgmSource.volume = musicVolume;
            _bgmSource.Play();
        }

        public void PlayHindiVoiceover(string resourceClipKey)
        {
            if (string.IsNullOrEmpty(resourceClipKey)) return;

            AudioClip vo = Resources.Load<AudioClip>($"Audio/VO/{resourceClipKey}");
            if (vo != null)
            {
                _voSource.Stop();
                _voSource.clip = vo;
                _voSource.volume = voiceVolume;
                _voSource.Play();

                if (_duckCoroutine != null) StopCoroutine(_duckCoroutine);
                _duckCoroutine = StartCoroutine(DuckBgmDuringVoice(vo.length));
            }
        }

        public void PlayUIClick()
        {
            if (_sfxSource != null && _uiClickClip != null)
                _sfxSource.PlayOneShot(_uiClickClip, sfxVolume);
        }

        public void PlayCheckpointChime()
        {
            if (_sfxSource != null && _checkpointClip != null)
                _sfxSource.PlayOneShot(_checkpointClip, sfxVolume);
        }

        private IEnumerator DuckBgmDuringVoice(float duration)
        {
            _bgmSource.volume = musicVolume * 0.35f;
            yield return new WaitForSecondsRealtime(duration + 0.2f);
            _bgmSource.volume = musicVolume;
        }

        private static AudioClip CreateToneClip(string name, float freq, float duration, float amp)
        {
            int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float env = 1f - (i / (float)samples);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * amp * env;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChordClip(string name, float[] freqs, float duration, float amp)
        {
            int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float env = 1f - (i / (float)samples);
                float val = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    val += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                }
                data[i] = (val / freqs.Length) * amp * env;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateHeroicPulseFallback()
        {
            int sampleRate = 22050;
            float duration = 4.0f;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float beat = Mathf.Abs(Mathf.Sin(Mathf.PI * 2f * t));
                float bass = Mathf.Sin(2f * Mathf.PI * 73.42f * t) * 0.16f; // D2 heroic drone
                float fifth = Mathf.Sin(2f * Mathf.PI * 110.0f * t) * 0.10f * beat; // A2 pulse
                data[i] = bass + fifth;
            }
            AudioClip clip = AudioClip.Create("HeroicThriller_Fallback", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
