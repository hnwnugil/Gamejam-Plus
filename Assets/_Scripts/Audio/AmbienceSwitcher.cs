using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using WarungMadura.Core;
using Random = UnityEngine.Random;

namespace WarungMadura.Audio
{
    /// <summary>
    /// Ambience warung malam: beberapa loop (jangkrik, kipas, dengung lampu).
    /// NightStarted: loop fade in. GameEnded: semua fade out. Loop tetap jalan saat setoran dan
    /// cutscene; peredamannya diatur snapshot Cutscene di MIX_Main, bukan di sini.
    /// Tidak menyentuh state gameplay.
    /// </summary>
    public class AmbienceSwitcher : MonoBehaviour
    {
        [Serializable]
        private class Loop
        {
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume = 1f;
            [NonSerialized] public AudioSource Source;
        }

        [SerializeField] private AudioMixerGroup _ambienceGroup;
        [SerializeField] private Loop[] _loops;
        [Tooltip("Pengali volume per malam: elemen 0 = malam 1, dst. Kosong = 1.")]
        [SerializeField] private float[] _nightVolume = { 1f, 1f, 0.8f };
        [SerializeField] private float _fadeIn = 2f;
        [SerializeField] private float _fadeOut = 1.5f;

        [Header("Ducking saat pembeli bicara")]
        [Tooltip("Pengali volume ambience saat voice berbunyi. 0.5 = setengah.")]
        [SerializeField, Range(0f, 1f)] private float _duckLevel = 0.5f;
        [SerializeField] private float _duckDown = 0.15f;   // detik untuk turun
        [SerializeField] private float _duckUp = 0.5f;      // detik untuk naik kembali

        private float _level;            // 0..1, fade bersama untuk semua loop
        private float _nightMul = 1f;
        private float _duckMul = 1f;
        private bool _ducked;
        private Coroutine _fade;

        /// <summary>Dipanggil VoiceBabble: true saat pembeli mulai bicara, false saat selesai.</summary>
        public void SetDucked(bool ducked) => _ducked = ducked;

        private void Update()
        {
            float target = _ducked ? _duckLevel : 1f;
            if (Mathf.Approximately(_duckMul, target)) return;
            float seconds = _ducked ? _duckDown : _duckUp;
            float step = seconds > 0f ? Time.deltaTime * (1f - _duckLevel) / seconds : 1f;
            _duckMul = Mathf.MoveTowards(_duckMul, target, step);
            ApplyVolumes();
        }

        private void Awake()
        {
            if (_loops == null) _loops = new Loop[0];
            foreach (var loop in _loops)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = true;
                src.clip = loop.Clip;
                src.outputAudioMixerGroup = _ambienceGroup;
                src.spatialBlend = 0f;
                loop.Source = src;
            }
            ApplyVolumes();
        }

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNightStarted;
            GameEvents.GameEnded += OnGameEnded;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNightStarted;
            GameEvents.GameEnded -= OnGameEnded;
        }

        private void OnNightStarted(int night)
        {
            int i = night - 1;
            _nightMul = _nightVolume != null && i >= 0 && i < _nightVolume.Length ? _nightVolume[i] : 1f;

            foreach (var loop in _loops)
            {
                if (loop.Clip == null || loop.Source.isPlaying) continue;
                loop.Source.time = Random.Range(0f, loop.Clip.length);   // mulai dari titik acak
                loop.Source.Play();
            }
            FadeTo(1f, _fadeIn, false);
        }

        private void OnGameEnded(EndingId id) => FadeTo(0f, _fadeOut, true);

        private void FadeTo(float target, float seconds, bool stopAfter)
        {
            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(Fade(target, seconds, stopAfter));
        }

        private IEnumerator Fade(float target, float seconds, bool stopAfter)
        {
            float from = _level;
            if (seconds > 0f)
                yield return SimpleTween.Run(seconds, null, t => { _level = Mathf.Lerp(from, target, t); ApplyVolumes(); });
            _level = target;
            ApplyVolumes();
            if (stopAfter) foreach (var loop in _loops) loop.Source.Stop();
            _fade = null;
        }

        private void ApplyVolumes()
        {
            foreach (var loop in _loops)
                if (loop.Source != null) loop.Source.volume = loop.Volume * _nightMul * _level * _duckMul;
        }
    }
}