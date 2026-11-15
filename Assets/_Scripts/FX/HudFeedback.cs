using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// "Rasa" HUD, hanya visual:
    /// - Uang bertambah: panel uang membal, angka berkilau emas, teks "+Rp X" melayang naik lalu hilang.
    /// - Uang berkurang (memberi utang): efek yang sama, tetapi merah dan teksnya "-Rp X".
    /// - Kesabaran pembeli menipis: bar kesabaran berdenyut dan isinya berkedip merah terang.
    /// Membaca kesabaran lewat ICustomerReader (GameManager); tidak mengubah state gameplay.
    /// </summary>
    public class HudFeedback : MonoBehaviour
    {
        [Header("Uang")]
        [SerializeField] private RectTransform _moneyPanel;
        [SerializeField] private TMP_Text _moneyText;
        [SerializeField] private Color _flashColor = new Color32(0xFF, 0xE0, 0x8A, 0xFF);
        [SerializeField] private Color _lossColor = new Color32(0xFF, 0x4A, 0x3A, 0xFF);
        [SerializeField] private float _punchScale = 1.12f;
        [SerializeField] private float _punchTime = 0.3f;
        [Tooltip("Teks melayang \"+Rp X\". Kosong = tidak ada teks melayang.")]
        [SerializeField] private TMP_Text _floatTemplate;
        [SerializeField] private float _floatRise = 46f;
        [SerializeField] private float _floatTime = 0.9f;

        [Header("Kesabaran")]
        [Tooltip("Objek yang mengimplementasikan ICustomerReader (GameManager).")]
        [SerializeField] private MonoBehaviour _reader;
        [SerializeField] private RectTransform _patienceBar;
        [SerializeField] private Image _patienceFill;
        [SerializeField, Range(0f, 1f)] private float _warnBelow = 0.3f;
        [SerializeField] private float _pulseSpeed = 2.5f;       // denyut per detik
        [SerializeField] private float _pulseScale = 0.05f;
        [SerializeField] private Color _warnColor = new Color32(0xFF, 0x4A, 0x3A, 0xFF);

        private int _lastMoney;
        private Color _moneyColor;
        private Vector3 _moneyScale = Vector3.one;
        private Coroutine _punch;
        private ICustomerReader _customer;
        private Vector3 _barScale = Vector3.one;
        private Color _fillColor;
        private bool _warning;

        private void Awake()
        {
            if (_moneyText != null) _moneyColor = _moneyText.color;
            if (_moneyPanel != null) _moneyScale = _moneyPanel.localScale;
            if (_patienceBar != null) _barScale = _patienceBar.localScale;
            if (_patienceFill != null) _fillColor = _patienceFill.color;
            _customer = _reader as ICustomerReader;
            if (_floatTemplate != null) _floatTemplate.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNightStarted;
            GameEvents.MoneyChanged += OnMoneyChanged;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNightStarted;
            GameEvents.MoneyChanged -= OnMoneyChanged;
            StopWarning();
        }

        // ---------- Uang ----------

        private void OnNightStarted(int night) => _lastMoney = 0;

        private void OnMoneyChanged(int money)
        {
            int delta = money - _lastMoney;
            _lastMoney = money;
            if (delta == 0) return;   // reset malam: tanpa efek
            bool gain = delta > 0;

            if (_punch != null) StopCoroutine(_punch);
            _punch = StartCoroutine(Punch(gain ? _flashColor : _lossColor));
            if (_floatTemplate != null)
                StartCoroutine(FloatText((gain ? "+Rp " : "-Rp ") + Format(Mathf.Abs(delta)),
                                         gain ? _floatTemplate.color : _lossColor));
        }

        private IEnumerator Punch(Color flash)
        {
            float t = 0f;
            while (t < _punchTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _punchTime);
                float bump = Mathf.Sin(k * Mathf.PI);                 // 0 -> 1 -> 0
                if (_moneyPanel != null) _moneyPanel.localScale = _moneyScale * Mathf.Lerp(1f, _punchScale, bump);
                if (_moneyText != null) _moneyText.color = Color.Lerp(_moneyColor, flash, 1f - k);
                yield return null;
            }
            if (_moneyPanel != null) _moneyPanel.localScale = _moneyScale;
            if (_moneyText != null) _moneyText.color = _moneyColor;
            _punch = null;
        }

        private IEnumerator FloatText(string text, Color c)
        {
            var label = Instantiate(_floatTemplate, _floatTemplate.transform.parent);
            label.gameObject.SetActive(true);
            label.text = text;
            var rt = (RectTransform)label.transform;
            Vector2 start = ((RectTransform)_floatTemplate.transform).anchoredPosition;
            float t = 0f;
            while (t < _floatTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _floatTime);
                rt.anchoredPosition = start + new Vector2(0f, _floatRise * (1f - (1f - k) * (1f - k)));   // ease-out
                c.a = k < 0.6f ? 1f : Mathf.Lerp(1f, 0f, (k - 0.6f) / 0.4f);
                label.color = c;
                yield return null;
            }
            Destroy(label.gameObject);
        }

        // ---------- Kesabaran ----------

        private void Update()
        {
            bool warn = _customer != null && _customer.Current != null
                        && _patienceBar != null && _patienceBar.gameObject.activeInHierarchy
                        && _customer.Patience01 < _warnBelow;
            if (!warn) { if (_warning) StopWarning(); return; }

            _warning = true;
            float beat = Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI * _pulseSpeed));
            _patienceBar.localScale = _barScale * (1f + _pulseScale * beat);
            if (_patienceFill != null) _patienceFill.color = Color.Lerp(_fillColor, _warnColor, beat);
        }

        private void StopWarning()
        {
            _warning = false;
            if (_patienceBar != null) _patienceBar.localScale = _barScale;
            if (_patienceFill != null) _patienceFill.color = _fillColor;
        }

        // Sama dengan MoneyText milik UI: titik sebagai pemisah ribuan, tanpa data kultur (aman di WebGL).
        private static string Format(int money) =>
            money.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
    }
}
