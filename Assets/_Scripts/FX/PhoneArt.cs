using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// HP pembeli memakai gambar UI/UX: casing + 3 halaman layar home yang bisa digeser (tombol kiri/kanan).
    /// Varian dipilih dari CustomerData.PhoneIsGambling (HP bersih / HP judol).
    /// Tombol aplikasi milik PhoneCard (Programmer) dipindah menjadi "hotspot" tak terlihat tepat di atas ikon
    /// yang tergambar, sesuai halaman. Mengetuk ikon tetap memanggil alur PhoneCard -> GameManager.OpenPhoneApp,
    /// jadi syarat dialog (mis. aplikasi mencurigakan dibuka) tetap jalan. Tidak mengubah state gameplay.
    /// </summary>
    public class PhoneArt : MonoBehaviour
    {
        [Serializable]
        private class Spot
        {
            public string AppLabel;     // sama dengan PhoneApp.Label
            public int Page;            // 0..halaman-1
            public Vector2 Center01;    // posisi ikon di gambar layar: x dari kiri, y dari ATAS (0..1)
        }

        [Serializable]
        private class Variant
        {
            public Sprite Casing;
            public Sprite[] Pages;
            public Spot[] Spots;
        }

        [SerializeField] private Image _casing;              // Image di objek PhoneCard
        [SerializeField] private Image _screen;              // anak "Screen"
        [SerializeField] private RectTransform[] _appButtons; // App0..App3, urutan sama dengan PhoneCard
        [SerializeField] private Button _prev, _next;
        [SerializeField] private Variant _clean;
        [SerializeField] private Variant _gambling;
        [Tooltip("Ukuran hotspot ikon, relatif terhadap layar (lebar, tinggi).")]
        [SerializeField] private Vector2 _spotSize = new Vector2(0.2f, 0.11f);

        private CustomerData _customer;
        private Variant _variant;
        private int _page;

        private void Awake()
        {
            if (_prev != null) _prev.onClick.AddListener(() => Turn(-1));
            if (_next != null) _next.onClick.AddListener(() => Turn(1));
        }

        private void OnEnable() => GameEvents.CustomerInspected += OnInspected;
        private void OnDisable() => GameEvents.CustomerInspected -= OnInspected;

        private void OnInspected(CustomerData c, InspectTool tool)
        {
            if (tool != InspectTool.Phone || c == null) return;
            _customer = c;
            _variant = c.PhoneIsGambling ? _gambling : _clean;
            _page = 0;
            // PhoneCard mengisi layar & tombol di event yang sama; terapkan sesudahnya
            StartCoroutine(ApplyNextFrame());
        }

        private IEnumerator ApplyNextFrame()
        {
            yield return null;
            Apply();
        }

        private void Turn(int dir)
        {
            if (_variant == null || _variant.Pages == null || _variant.Pages.Length == 0) return;
            int n = _variant.Pages.Length;
            _page = ((_page + dir) % n + n) % n;
            Apply();
        }

        private void Apply()
        {
            if (_variant == null || _customer == null) return;
            if (_casing != null && _variant.Casing != null) { _casing.sprite = _variant.Casing; _casing.color = Color.white; }
            if (_screen != null && _variant.Pages != null && _variant.Pages.Length > 0)
            {
                _screen.sprite = _variant.Pages[Mathf.Clamp(_page, 0, _variant.Pages.Length - 1)];
                _screen.color = Color.white;
            }

            var apps = _customer.PhoneApps;
            for (int i = 0; i < _appButtons.Length; i++)
            {
                var rt = _appButtons[i];
                if (rt == null) continue;
                var cg = rt.GetComponent<CanvasGroup>();
                if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();

                Spot spot = null;
                if (apps != null && i < apps.Length && apps[i] != null) spot = Find(apps[i].Label, _page);

                cg.alpha = 0f;   // ikon sudah tergambar di layar; tombol hanya area ketuk
                cg.interactable = spot != null;
                cg.blocksRaycasts = spot != null;
                if (spot == null) continue;

                var c = new Vector2(spot.Center01.x, 1f - spot.Center01.y);
                rt.anchorMin = c - _spotSize * 0.5f;
                rt.anchorMax = c + _spotSize * 0.5f;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }
        }

        private Spot Find(string label, int page)
        {
            if (_variant.Spots == null || string.IsNullOrEmpty(label)) return null;
            foreach (var s in _variant.Spots)
                if (s != null && s.Page == page && string.Equals(s.AppLabel, label, StringComparison.OrdinalIgnoreCase))
                    return s;
            return null;
        }
    }
}
