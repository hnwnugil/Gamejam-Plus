using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using WarungMadura.Core;
using Random = UnityEngine.Random;

namespace WarungMadura.Audio
{
    /// <summary>
    /// Suara pembeli gibberish: satu klip babble di-loop selama kalimat "diucapkan".
    /// Lama bicara sebanding jumlah huruf (teks UI muncul langsung, tanpa efek ketik).
    /// Pitch = CustomerData.VoicePitch +- jitter. Dipicu CustomerArrived (RequestText) dan
    /// CustomerAnswered (CustomerLine); berhenti saat keputusan atau pembeli pergi.
    /// Tidak menyentuh state gameplay.
    /// </summary>
    public class VoiceBabble : MonoBehaviour
    {
        [SerializeField] private AudioMixerGroup _voiceGroup;
        [SerializeField] private AudioClip _babble;                     // VO_Babble
        [Tooltip("Suara khusus per karakter, dicocokkan dengan awalan CustomerData.Id (mis. CUS_Ojol). " +
                 "Tidak cocok = _babble dengan VoicePitch.")]
        [SerializeField] private CharacterVoice[] _voices;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [Tooltip("Ambience diredam selama pembeli bicara. Kosong = tanpa ducking.")]
        [SerializeField] private AmbienceSwitcher _ambience;
        [SerializeField, Range(0f, 0.2f)] private float _pitchJitter = 0.05f;
        [Tooltip("Lama bicara per huruf (detik).")]
        [SerializeField] private float _secondsPerLetter = 0.05f;
        [SerializeField] private float _minDuration = 0.4f;
        [SerializeField] private float _maxDuration = 3f;
        [SerializeField] private float _fadeOut = 0.08f;
        [Tooltip("Tahan kalimat pembuka sampai SpeakPending() dipanggil, misalnya dari CustomerMotion " +
                 "saat pembeli sudah terlihat (bukan saat masih siluet). Mati = langsung bicara.")]
        [SerializeField] private bool _waitForShow;

        [Header("Ending Dipecat Juragan: juragan mengomel tanpa henti")]
        [SerializeField] private bool _scoldOnFired = true;
        [SerializeField] private float _scoldDelay = 0.8f;
        [SerializeField] private float _scoldPitch = 0.8f;                   // suara berat
        [SerializeField, Range(0f, 1f)] private float _scoldVolume = 0.85f;
        [SerializeField] private Vector2 _scoldPhrase = new Vector2(1.2f, 2.6f);   // lama satu omelan (detik)
        [SerializeField] private Vector2 _scoldGap = new Vector2(0.25f, 0.7f);     // jeda tarik napas

        [Serializable]
        private struct CharacterVoice
        {
            public string IdPrefix;
            public AudioClip Clip;
        }

        private AudioSource _src;
        private Coroutine _talk;
        private CustomerData _pendingCustomer;
        private string _pendingLine;

        private void Awake()
        {
            _src = gameObject.AddComponent<AudioSource>();
            _src.playOnAwake = false;
            _src.loop = true;
            _src.spatialBlend = 0f;
            _src.outputAudioMixerGroup = _voiceGroup;
        }

        private void OnEnable()
        {
            GameEvents.CustomerArrived += OnArrived;
            GameEvents.CustomerAnswered += OnAnswered;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerLeftImpatient += OnLeft;
            GameEvents.GameEnded += OnGameEnded;
        }

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnArrived;
            GameEvents.CustomerAnswered -= OnAnswered;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerLeftImpatient -= OnLeft;
            GameEvents.GameEnded -= OnGameEnded;
            Stop();
        }

        private void OnArrived(CustomerData c)
        {
            string line = c != null ? c.RequestText : null;
            if (!_waitForShow) { Say(c, line); return; }
            Stop();
            _pendingCustomer = c;
            _pendingLine = line;
        }

        /// <summary>Ucapkan kalimat pembuka yang ditahan (dipanggil saat pembeli mulai terlihat).</summary>
        public void SpeakPending()
        {
            if (_pendingLine == null) return;
            var c = _pendingCustomer;
            var line = _pendingLine;
            _pendingCustomer = null;
            _pendingLine = null;
            Say(c, line);
        }
        private void OnAnswered(CustomerData c, DialogueNode n) => Say(c, n != null ? n.CustomerLine : null);
        private void OnDecision(CustomerData c, Decision d) => StopAndForget();
        private void OnLeft(CustomerData c) => StopAndForget();

        private void OnGameEnded(EndingId id)
        {
            StopAndForget();
            if (_scoldOnFired && id == EndingId.DipecatJuragan && _babble != null)
                _talk = StartCoroutine(Scold());
        }

        // Omelan juragan berulang sampai scene ditinggalkan: frasa gibberish bersuara berat, jeda singkat.
        private IEnumerator Scold()
        {
            if (_scoldDelay > 0f) yield return new WaitForSeconds(_scoldDelay);
            while (true)
            {
                _src.clip = _babble;
                _src.pitch = _scoldPitch + Random.Range(-_pitchJitter, _pitchJitter);
                _src.volume = _scoldVolume;
                _src.time = Random.Range(0f, _babble.length);
                _src.Play();
                yield return new WaitForSeconds(Random.Range(_scoldPhrase.x, _scoldPhrase.y));
                if (_fadeOut > 0f)
                    yield return SimpleTween.Run(_fadeOut, null, t => _src.volume = Mathf.Lerp(_scoldVolume, 0f, t));
                _src.Stop();
                yield return new WaitForSeconds(Random.Range(_scoldGap.x, _scoldGap.y));
            }
        }

        private void StopAndForget()
        {
            _pendingCustomer = null;   // pembeli pergi sebelum sempat terlihat: jangan bicara lagi
            _pendingLine = null;
            Stop();
        }

        private void Say(CustomerData c, string line)
        {
            Stop();
            var clip = VoiceFor(c, out bool own);
            if (clip == null || string.IsNullOrEmpty(line)) return;

            int letters = 0;
            foreach (char ch in line) if (char.IsLetter(ch)) letters++;
            if (letters == 0) return;

            float duration = Mathf.Clamp(letters * _secondsPerLetter, _minDuration, _maxDuration);
            // Suara khusus karakter sudah punya warna sendiri; VoicePitch hanya untuk babble umum.
            float basePitch = !own && c != null && c.VoicePitch > 0f ? c.VoicePitch : 1f;
            _talk = StartCoroutine(Talk(clip, duration, basePitch + Random.Range(-_pitchJitter, _pitchJitter)));
        }

        private AudioClip VoiceFor(CustomerData c, out bool own)
        {
            own = false;
            if (c != null && !string.IsNullOrEmpty(c.Id) && _voices != null)
                foreach (var v in _voices)
                    if (v.Clip != null && !string.IsNullOrEmpty(v.IdPrefix) &&
                        c.Id.StartsWith(v.IdPrefix, StringComparison.Ordinal))
                    {
                        own = true;
                        return v.Clip;
                    }
            return _babble;
        }

        private IEnumerator Talk(AudioClip clip, float duration, float pitch)
        {
            _src.clip = clip;
            _src.pitch = pitch;
            _src.volume = _volume;
            _src.time = Random.Range(0f, clip.length);   // titik mulai acak supaya tiap kalimat beda
            _src.Play();
            if (_ambience != null) _ambience.SetDucked(true);

            float hold = Mathf.Max(0f, duration - _fadeOut);
            if (hold > 0f) yield return new WaitForSeconds(hold);
            if (_fadeOut > 0f)
                yield return SimpleTween.Run(_fadeOut, null, t => _src.volume = Mathf.Lerp(_volume, 0f, t));
            _src.Stop();
            if (_ambience != null) _ambience.SetDucked(false);
            _talk = null;
        }

        private void Stop()
        {
            if (_talk != null) { StopCoroutine(_talk); _talk = null; }
            if (_src != null) _src.Stop();
            if (_ambience != null) _ambience.SetDucked(false);
        }
    }
}
