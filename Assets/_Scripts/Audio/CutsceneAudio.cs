using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using WarungMadura.Core;

namespace WarungMadura.Audio
{
    /// <summary>
    /// Audio cutscene: CutsceneStarted -> pindah ke snapshot Cutscene + putar stinger.
    /// Stinger dari CutsceneData.Stinger; kalau kosong pakai cadangan sesuai IsBad.
    /// CutsceneEnded -> kembali ke snapshot Default setelah jeda singkat, supaya cutscene
    /// berurutan (Ended + Started di frame yang sama) tidak membuat musik naik-turun.
    /// Tidak menyentuh state gameplay.
    /// </summary>
    public class CutsceneAudio : MonoBehaviour
    {
        [SerializeField] private AudioManager _audio;
        [SerializeField] private AudioMixerSnapshot _default;
        [SerializeField] private AudioMixerSnapshot _cutscene;
        [SerializeField] private AudioClip _badStinger;     // cadangan bila Stinger kosong & IsBad
        [SerializeField] private AudioClip _goodStinger;    // cadangan bila Stinger kosong & baik (boleh kosong)
        [SerializeField, Range(0f, 1f)] private float _stingerVolume = 1f;
        [SerializeField] private float _toCutscene = 0.4f;  // detik transisi masuk
        [SerializeField] private float _toDefault = 0.8f;   // detik transisi keluar
        [SerializeField] private float _releaseDelay = 0.1f;

        private Coroutine _release;

        private void OnEnable()
        {
            GameEvents.CutsceneStarted += OnStarted;
            GameEvents.CutsceneEnded += OnEnded;
        }

        private void OnDisable()
        {
            GameEvents.CutsceneStarted -= OnStarted;
            GameEvents.CutsceneEnded -= OnEnded;
        }

        private void OnStarted(CutsceneData c)
        {
            if (_release != null) { StopCoroutine(_release); _release = null; }
            if (_cutscene != null) _cutscene.TransitionTo(_toCutscene);

            AudioClip clip = c.Stinger != null ? c.Stinger : (c.IsBad ? _badStinger : _goodStinger);
            if (_audio != null) _audio.PlaySfx(clip, _stingerVolume);
        }

        private void OnEnded(CutsceneData c)
        {
            if (_release != null) StopCoroutine(_release);
            _release = StartCoroutine(Release());
        }

        private IEnumerator Release()
        {
            yield return new WaitForSeconds(_releaseDelay);
            if (_default != null) _default.TransitionTo(_toDefault);
            _release = null;
        }
    }
}