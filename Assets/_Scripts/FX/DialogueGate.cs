using System.Collections;
using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Menahan UI pembeli selama ia masih berupa siluet.
    /// CustomerArrived: grup "_hidden" (bubble, pilihan, bar kesabaran) disembunyikan, grup "_locked"
    /// (tombol Layani/Tolak/KTP/HP) diredupkan dan tidak bisa diklik.
    /// Show() (dipanggil CustomerMotion saat pembeli mulai terlihat): semuanya aktif bersamaan.
    /// Memakai CanvasGroup, jadi SetActive/interactable milik HUD Programmer tetap berjalan seperti biasa.
    /// Hanya visual; tidak mengubah state gameplay.
    /// </summary>
    public class DialogueGate : MonoBehaviour
    {
        [Tooltip("Disembunyikan penuh sampai pembeli terlihat.")]
        [SerializeField] private CanvasGroup[] _groups;     // RequestBubble, DialogueChoices, PatienceBar
        [Tooltip("Tetap terlihat tapi redup dan tidak bisa diklik sampai pembeli terlihat.")]
        [SerializeField] private CanvasGroup[] _locked;     // BtnKtp, BtnPhone, BtnRefuse, BtnServe
        [SerializeField, Range(0f, 1f)] private float _lockedAlpha = 0.45f;
        [SerializeField] private float _fadeIn = 0.2f;
        [Tooltip("Pengaman: bila Show() tidak pernah dipanggil, tampilkan setelah sekian detik.")]
        [SerializeField] private float _maxWait = 3f;

        private Coroutine _run;

        private void OnEnable() => GameEvents.CustomerArrived += OnArrived;

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnArrived;
            Apply(1f, true);
        }

        private void OnArrived(CustomerData c)
        {
            if (_run != null) StopCoroutine(_run);
            Apply(0f, false);
            _run = StartCoroutine(Fallback());
        }

        /// <summary>Aktifkan UI pembeli (dipanggil saat pembeli sudah terlihat).</summary>
        public void Show()
        {
            if (_run != null) StopCoroutine(_run);
            _run = StartCoroutine(FadeIn());
        }

        private IEnumerator Fallback()
        {
            yield return new WaitForSeconds(_maxWait);
            _run = StartCoroutine(FadeIn());
        }

        private IEnumerator FadeIn()
        {
            Apply(0f, true);   // langsung bisa diklik begitu mulai muncul
            if (_fadeIn > 0f) yield return SimpleTween.Run(_fadeIn, null, t => Apply(t, true));
            Apply(1f, true);
            _run = null;
        }

        // t: 0 = tertahan, 1 = aktif penuh
        private void Apply(float t, bool interactive)
        {
            Set(_groups, t, interactive);
            Set(_locked, Mathf.Lerp(_lockedAlpha, 1f, t), interactive);
        }

        private static void Set(CanvasGroup[] groups, float alpha, bool interactive)
        {
            if (groups == null) return;
            foreach (var g in groups)
            {
                if (g == null) continue;
                g.alpha = alpha;
                g.interactable = interactive;
                g.blocksRaycasts = interactive;
            }
        }
    }
}
