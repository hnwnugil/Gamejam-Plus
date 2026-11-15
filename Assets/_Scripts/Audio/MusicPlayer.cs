using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using WarungMadura.Core;
using Random = UnityEngine.Random;

namespace WarungMadura.Audio
{
    /// <summary>
    /// Musik: radio dangdut loop selama malam, jingle rekap saat ShiftEnded,
    /// musik ending sesuai EndingId saat GameEnded. Ducking saat cutscene diurus
    /// snapshot Cutscene di MIX_Main. Tidak menyentuh state gameplay.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] private AudioMixerGroup _musicGroup;

        [Header("Radio")]
        [SerializeField] private AudioClip _radio;                 // MUS_Radio
        [SerializeField, Range(0f, 1f)] private float _radioVolume = 0.6f;
        [SerializeField] private float _radioFadeIn = 1.5f;
        [SerializeField] private float _radioFadeOut = 0.6f;

        [Header("Jingle rekap")]
        [SerializeField] private AudioClip _recapJingle;           // MUS_JingleRekap
        [SerializeField, Range(0f, 1f)] private float _jingleVolume = 0.9f;

        [Header("Ending (urutan = EndingId)")]
        [Tooltip("0 = WarungBerkah, 1 = LarisTapiRusak, 2 = DipecatJuragan")]
        [SerializeField] private AudioClip[] _endings = new AudioClip[3];
        [SerializeField, Range(0f, 1f)] private float _endingVolume = 0.9f;
        [Tooltip("Pengali volume per ending (urutan sama dengan Endings) untuk menyamakan kekerasan file. Kosong = 1.")]
        [SerializeField] private float[] _endingGain = { 1f, 1f, 1f };

        private AudioSource _radioSrc;
        private AudioSource _oneShotSrc;
        private Coroutine _radioFade;

        private void Awake()
        {
            _radioSrc = CreateSource(true);
            _oneShotSrc = CreateSource(false);
        }

        private AudioSource CreateSource(bool loop)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.outputAudioMixerGroup = _musicGroup;
            return src;
        }

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNightStarted;
            GameEvents.ShiftEnded += OnShiftEnded;
            GameEvents.GameEnded += OnGameEnded;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNightStarted;
            GameEvents.ShiftEnded -= OnShiftEnded;
            GameEvents.GameEnded -= OnGameEnded;
        }

        private void OnNightStarted(int night)
        {
            _oneShotSrc.Stop();
            if (_radio == null) return;
            if (!_radioSrc.isPlaying)
            {
                _radioSrc.clip = _radio;
                _radioSrc.time = Random.Range(0f, _radio.length);   // seperti menyalakan radio di tengah lagu
                _radioSrc.volume = 0f;
                _radioSrc.Play();
            }
            FadeRadio(_radioVolume, _radioFadeIn, false);
        }

        private void OnShiftEnded()
        {
            FadeRadio(0f, _radioFadeOut, true);
            PlayOnce(_recapJingle, _jingleVolume);
        }

        private void OnGameEnded(EndingId id)
        {
            FadeRadio(0f, _radioFadeOut, true);
            int i = (int)id;
            float gain = _endingGain != null && i >= 0 && i < _endingGain.Length ? _endingGain[i] : 1f;
            PlayOnce(_endings != null && i >= 0 && i < _endings.Length ? _endings[i] : null, Mathf.Clamp01(_endingVolume * gain));
        }

        private void PlayOnce(AudioClip clip, float volume)
        {
            _oneShotSrc.Stop();
            if (clip == null) return;
            _oneShotSrc.clip = clip;
            _oneShotSrc.volume = volume;
            _oneShotSrc.Play();
        }

        private void FadeRadio(float target, float seconds, bool stopAfter)
        {
            if (_radioFade != null) StopCoroutine(_radioFade);
            _radioFade = StartCoroutine(Fade(target, seconds, stopAfter));
        }

        private IEnumerator Fade(float target, float seconds, bool stopAfter)
        {
            float from = _radioSrc.volume;
            if (seconds > 0f)
                yield return SimpleTween.Run(seconds, null, t => _radioSrc.volume = Mathf.Lerp(from, target, t));
            _radioSrc.volume = target;
            if (stopAfter) _radioSrc.Stop();
            _radioFade = null;
        }
    }
}
