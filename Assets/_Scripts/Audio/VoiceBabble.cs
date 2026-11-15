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
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [Tooltip("Ambience diredam selama pembeli bicara. Kosong = tanpa ducking.")]
        [SerializeField] private AmbienceSwitcher _ambience;
        [SerializeField, Range(0f, 0.2f)] private float _pitchJitter = 0.05f;
        [Tooltip("Lama bicara per huruf (detik).")]
        [SerializeField] private float _secondsPerLetter = 0.05f;
        [SerializeField] private float _minDuration = 0.4f;
        [SerializeField] private float _maxDuration = 3f;
        [SerializeField] private float _fadeOut = 0.08f;

        private AudioSource _src;
        private Coroutine _talk;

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
        }

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnArrived;
            GameEvents.CustomerAnswered -= OnAnswered;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerLeftImpatient -= OnLeft;
            Stop();
        }

        private void OnArrived(CustomerData c) => Say(c, c != null ? c.RequestText : null);
        private void OnAnswered(CustomerData c, DialogueNode n) => Say(c, n != null ? n.CustomerLine : null);
        private void OnDecision(CustomerData c, Decision d) => Stop();
        private void OnLeft(CustomerData c) => Stop();

        private void Say(CustomerData c, string line)
        {
            Stop();
            if (_babble == null || string.IsNullOrEmpty(line)) return;

            int letters = 0;
            foreach (char ch in line) if (char.IsLetter(ch)) letters++;
            if (letters == 0) return;

            float duration = Mathf.Clamp(letters * _secondsPerLetter, _minDuration, _maxDuration);
            float basePitch = c != null && c.VoicePitch > 0f ? c.VoicePitch : 1f;
            _talk = StartCoroutine(Talk(duration, basePitch + Random.Range(-_pitchJitter, _pitchJitter)));
        }

        private IEnumerator Talk(float duration, float pitch)
        {
            _src.clip = _babble;
            _src.pitch = pitch;
            _src.volume = _volume;
            _src.time = Random.Range(0f, _babble.length);   // titik mulai acak supaya tiap kalimat beda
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
