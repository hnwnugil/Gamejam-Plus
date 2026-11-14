using System.Collections;
using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Layar hitam full-screen untuk transisi. Hanya bereaksi pada event; tidak menahan alur game.
    /// GameManager menampilkan layar baru di frame yang sama dengan event-nya, jadi fade selalu
    /// "masuk dari hitam":
    /// - NightStarted / GameEnded: hitam -> terang.
    /// - ShiftEnded: kedip hitam singkat (layar setoran muncul di frame yang sama).
    /// - CutsceneStarted: hitam -> terang, lalu kembali hitam tepat saat Duration habis,
    ///   supaya cutscene berikutnya (atau malam berikutnya) mulai dari hitam.
    /// Canvas ini harus di atas semua UI (Sort Order tinggi) dan tidak memblokir klik.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFade : MonoBehaviour
    {
        [SerializeField] private bool _startBlack = true;          // scene dibuka hitam, terang saat NightStarted
        [Header("Malam & ending")]
        [SerializeField] private float _nightFadeIn = 0.8f;
        [SerializeField] private float _endingFadeIn = 1.2f;
        [Header("Tutup shift (kedip)")]
        [SerializeField] private float _shiftDipOut = 0.15f;
        [SerializeField] private float _shiftDipIn = 0.35f;
        [Header("Cutscene")]
        [SerializeField] private float _cutsceneFadeIn = 0.4f;
        [SerializeField] private float _cutsceneFadeOut = 0.4f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private CanvasGroup _group;
        private Coroutine _running;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.blocksRaycasts = false;   // jangan pernah menghalangi klik tombol game
            _group.interactable = false;
            _group.alpha = _startBlack ? 1f : 0f;
        }

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNightStarted;
            GameEvents.ShiftEnded += OnShiftEnded;
            GameEvents.CutsceneStarted += OnCutsceneStarted;
            GameEvents.GameEnded += OnGameEnded;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNightStarted;
            GameEvents.ShiftEnded -= OnShiftEnded;
            GameEvents.CutsceneStarted -= OnCutsceneStarted;
            GameEvents.GameEnded -= OnGameEnded;
        }

        private void OnNightStarted(int night) => Play(FadeFromBlack(_nightFadeIn));
        private void OnGameEnded(EndingId id) => Play(FadeFromBlack(_endingFadeIn));
        private void OnShiftEnded() => Play(Dip());
        private void OnCutsceneStarted(CutsceneData c) => Play(Cutscene(c.Duration));

        private IEnumerator FadeFromBlack(float seconds)
        {
            _group.alpha = 1f;
            yield return Fade(1f, 0f, seconds);
        }

        private IEnumerator Dip()
        {
            yield return Fade(_group.alpha, 1f, _shiftDipOut);
            yield return Fade(1f, 0f, _shiftDipIn);
        }

        private IEnumerator Cutscene(float duration)
        {
            // Fade dijepit supaya cutscene pendek tetap sempat terlihat.
            float fadeIn = Mathf.Min(_cutsceneFadeIn, duration * 0.5f);
            float fadeOut = Mathf.Min(_cutsceneFadeOut, duration * 0.5f);
            _group.alpha = 1f;
            yield return Fade(1f, 0f, fadeIn);
            float hold = duration - fadeIn - fadeOut;
            if (hold > 0f) yield return new WaitForSeconds(hold);
            yield return Fade(0f, 1f, fadeOut);
        }

        private IEnumerator Fade(float from, float to, float seconds)
        {
            if (seconds <= 0f) { _group.alpha = to; yield break; }
            yield return SimpleTween.Run(seconds, _curve, t => _group.alpha = Mathf.LerpUnclamped(from, to, t));
        }

        // Fade baru selalu menggantikan yang sedang berjalan.
        private void Play(IEnumerator routine)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(routine);
        }
    }
}