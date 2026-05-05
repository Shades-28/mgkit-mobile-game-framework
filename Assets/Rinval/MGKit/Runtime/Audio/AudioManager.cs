using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Tag-driven audio service. One AudioConfig holds master volumes + the tag→clip map. Gameplay code calls Play("coin_pickup") and never sees an AudioClip reference. Mobile-optimized: pooled AudioSources, no per-call allocations on the hot path.</summary>
    [AddComponentMenu("MGKit/Audio Manager")]
    [DefaultExecutionOrder(-900)]
    public class AudioManager : MonoBehaviour, IService
    {
        public static AudioManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private AudioConfig _config;
        private bool _muted;

        private AudioSource _music;

        public string ServiceName => "AudioManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public AudioConfig Config { get => _config; set => _config = value; }

        public float SfxVolume
        {
            get => _config != null ? _config.sfxVolume : 1f;
            set { if (_config != null) _config.sfxVolume = Mathf.Clamp01(value); }
        }
        public float MusicVolume
        {
            get => _config != null ? _config.musicVolume : 1f;
            set { if (_config != null) { _config.musicVolume = Mathf.Clamp01(value); if (_music != null) _music.volume = _config.musicVolume; } }
        }
        public float UiVolume
        {
            get => _config != null ? _config.uiVolume : 1f;
            set { if (_config != null) _config.uiVolume = Mathf.Clamp01(value); }
        }
        public float AmbientVolume
        {
            get => _config != null ? _config.ambientVolume : 1f;
            set { if (_config != null) _config.ambientVolume = Mathf.Clamp01(value); }
        }
        public bool Muted
        {
            get => _muted;
            set { _muted = value; if (_music != null) _music.mute = value; }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            if (_config != null) _muted = _config.startMuted;
            IsReady = true;
            yield break;
        }

        public void Shutdown()
        {
            AudioSourcePool.StopAll();
            _music = null;
            IsReady = false;
        }

        // -- Tag-driven API --

        public void Play(string tag)
        {
            if (_muted) return;
            if (_config == null) { MSLogger.Warn($"AudioManager: no AudioConfig assigned (tag '{tag}' not played)"); return; }
            if (!_config.TryGet(tag, out var entry)) { MSLogger.Warn($"AudioManager: tag '{tag}' not in config"); return; }
            if (entry.clip == null) return;
            if (entry.category == AudioCategory.Music) { PlayMusicEntry(entry, 1f); return; }

            var s = AudioSourcePool.Acquire();
            s.clip = entry.clip;
            s.loop = entry.loop;
            s.spatialBlend = 0f;
            s.volume = ScaleByCategory(entry.category) * (entry.volumeScale > 0f ? entry.volumeScale : 1f);
            s.pitch = (entry.pitchMin > 0f && entry.pitchMax >= entry.pitchMin) ? Random.Range(entry.pitchMin, entry.pitchMax) : 1f;
            s.Play();
        }

        public void PlayMusic(string tag, float crossfadeSeconds = 1f)
        {
            if (_config == null) { MSLogger.Warn($"AudioManager: no AudioConfig assigned (music tag '{tag}' not played)"); return; }
            if (!_config.TryGet(tag, out var entry)) { MSLogger.Warn($"AudioManager: music tag '{tag}' not in config"); return; }
            if (entry.clip == null) return;
            PlayMusicEntry(entry, crossfadeSeconds);
        }

        private void PlayMusicEntry(AudioClipEntry entry, float crossfadeSeconds)
        {
            CoroutineRunner.Run(CrossfadeRoutine(entry.clip, Mathf.Max(0f, crossfadeSeconds), entry.volumeScale > 0f ? entry.volumeScale : 1f));
        }

        // -- Direct-clip API for one-off / dynamic clips --

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (_muted || clip == null) return;
            var s = AudioSourcePool.Acquire();
            s.clip = clip; s.loop = false; s.spatialBlend = 0f;
            s.volume = Mathf.Clamp01(volume) * SfxVolume;
            s.pitch = 1f;
            s.Play();
        }

        public void PlaySfxSpatial(AudioClip clip, Vector3 worldPos, float volume = 1f)
        {
            if (_muted || clip == null) return;
            var s = AudioSourcePool.Acquire();
            s.clip = clip; s.loop = false; s.spatialBlend = 1f;
            s.transform.position = worldPos;
            s.volume = Mathf.Clamp01(volume) * SfxVolume;
            s.Play();
        }

        public void PlayMusicClip(AudioClip clip, float crossfadeSeconds = 1f)
        {
            if (clip == null) return;
            CoroutineRunner.Run(CrossfadeRoutine(clip, Mathf.Max(0f, crossfadeSeconds), 1f));
        }

        public void DuckMusic(float to, float seconds)
        {
            if (_music == null) return;
            CoroutineRunner.Run(DuckRoutine(to, Mathf.Max(0f, seconds)));
        }

        public void StopAllSfx() => AudioSourcePool.StopAll();

        public void Mute(bool on) => Muted = on;

        // -- internal --

        private float ScaleByCategory(AudioCategory cat)
        {
            switch (cat)
            {
                case AudioCategory.Music: return MusicVolume;
                case AudioCategory.UI: return UiVolume;
                case AudioCategory.Ambient: return AmbientVolume;
                default: return SfxVolume;
            }
        }

        private IEnumerator CrossfadeRoutine(AudioClip next, float dur, float entryVolumeScale)
        {
            var old = _music;
            var fresh = AudioSourcePool.Acquire();
            fresh.clip = next; fresh.loop = true; fresh.spatialBlend = 0f;
            fresh.volume = 0f; fresh.mute = _muted; fresh.pitch = 1f;
            fresh.Play();
            float t = 0f;
            float oldStart = old != null ? old.volume : 0f;
            float target = MusicVolume * entryVolumeScale;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / Mathf.Max(0.001f, dur));
                fresh.volume = Mathf.Lerp(0f, target, k);
                if (old != null) old.volume = Mathf.Lerp(oldStart, 0f, k);
                yield return null;
            }
            fresh.volume = target;
            if (old != null) old.Stop();
            _music = fresh;
        }

        private IEnumerator DuckRoutine(float to, float seconds)
        {
            var src = _music;
            float start = src.volume;
            float t = 0f;
            while (t < seconds)
            {
                if (src == null) yield break;
                t += Time.unscaledDeltaTime;
                src.volume = Mathf.Lerp(start, to, seconds <= 0f ? 1f : t / seconds);
                yield return null;
            }
            if (src != null) src.volume = to;
        }
    }
}
