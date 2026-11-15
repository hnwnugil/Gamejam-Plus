using System;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Menampilkan gambar KTP buatan UI/UX di kartu KTP, dicocokkan lewat CustomerData.KtpName.
    /// Bila ada gambarnya: teks dinamis kartu (judul, foto, nama, TTL, alamat) disembunyikan karena
    /// sudah tergambar. Bila tidak ada: kartu tampil seperti biasa (teks dari data).
    /// Hanya visual; KtpCard milik Programmer tetap yang mengatur kapan kartu muncul.
    /// </summary>
    public class KtpArt : MonoBehaviour
    {
        [Serializable]
        private class Entry
        {
            public string KtpName;
            public Sprite Art;
        }

        [SerializeField] private Image _art;                 // anak kartu, memenuhi kartu
        [SerializeField] private Image _cardBackground;      // gambar dasar kartu (dibuat transparan saat ada art)
        [SerializeField] private GameObject[] _hideWhenArt;  // teks/foto dinamis kartu
        [SerializeField] private Entry[] _entries;

        private Color _bgColor;

        private void Awake()
        {
            if (_cardBackground != null) _bgColor = _cardBackground.color;
            if (_art != null) _art.enabled = false;
        }

        private void OnEnable() => GameEvents.CustomerInspected += OnInspected;
        private void OnDisable() => GameEvents.CustomerInspected -= OnInspected;

        private void OnInspected(CustomerData c, InspectTool tool)
        {
            if (tool != InspectTool.KTP || c == null || !c.HasKTP) return;
            var art = Find(c.KtpName);
            bool has = art != null;

            if (_art != null) { _art.sprite = art; _art.enabled = has; }
            if (_cardBackground != null)
            {
                var col = _bgColor;
                if (has) col.a = 0f;
                _cardBackground.color = col;
            }
            if (_hideWhenArt != null)
                foreach (var go in _hideWhenArt) if (go != null) go.SetActive(!has);
        }

        private Sprite Find(string ktpName)
        {
            if (string.IsNullOrEmpty(ktpName) || _entries == null) return null;
            string key = ktpName.Trim();
            foreach (var e in _entries)
                if (e != null && e.Art != null && string.Equals(e.KtpName?.Trim(), key, StringComparison.OrdinalIgnoreCase))
                    return e.Art;
            return null;
        }
    }
}
