using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// KHUSUS SANDBOX Tech Art: tiruan CutscenePlayer supaya ilustrasi + fade + audio cutscene
    /// bisa dites lewat FxTestRaiser. Menampilkan CutsceneData.Background (atau _fallback bila
    /// kosong) saat CutsceneStarted, menyembunyikan panel saat CutsceneEnded.
    /// Jangan dibawa ke scene utama; di sana yang dipakai CutscenePlayer milik Programmer.
    /// </summary>
    public class CutsceneMock : MonoBehaviour
    {
        [SerializeField] private GameObject _root;      // panel, dimatikan saat tidak ada cutscene
        [SerializeField] private Image _illustration;
        [Tooltip("Dipakai bila CutsceneData.Background kosong.")]
        [SerializeField] private Sprite _fallback;

        private void Awake()
        {
            if (_root != null) _root.SetActive(false);
        }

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
            if (_illustration != null)
            {
                var sprite = c != null && c.Background != null ? c.Background : _fallback;
                _illustration.sprite = sprite;
                _illustration.enabled = sprite != null;
            }
            if (_root != null) _root.SetActive(true);
        }

        private void OnEnded(CutsceneData c)
        {
            if (_root != null) _root.SetActive(false);
        }
    }
}
