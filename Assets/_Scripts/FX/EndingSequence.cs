using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Layar ending tampil bertahap: judul ending muncul pelan, lalu rekap permainan, lalu tombol.
    /// Rekap dihitung sendiri dari event (malam, dilayani, ditolak, kejadian buruk, uang terkumpul);
    /// tidak membaca atau mengubah state gameplay. EndingScreen milik Programmer tetap yang memilih panel.
    /// </summary>
    public class EndingSequence : MonoBehaviour
    {
        [SerializeField] private TMP_Text[] _panels;          // PanelWarungBerkah, PanelLarisTapiRusak, PanelDipecatJuragan
        [SerializeField] private TMP_Text _stats;
        [SerializeField] private CanvasGroup _button;
        [SerializeField] private Color _titleColor = new Color32(0xE0, 0xBA, 0x9D, 0xFF);
        [SerializeField] private Color _statsColor = new Color32(0xB8, 0xA8, 0x9A, 0xFF);

        [Header("Waktu (detik)")]
        [SerializeField] private float _titleDelay = 0.6f;
        [SerializeField] private float _titleFade = 1.2f;
        [SerializeField] private float _statsDelay = 0.5f;
        [SerializeField] private float _statsFade = 0.8f;
        [SerializeField] private float _buttonDelay = 0.4f;
        [SerializeField] private float _buttonFade = 0.5f;

        private int _nights, _served, _refused, _bad, _earned, _lastMoney;

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNight;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CutsceneStarted += OnCutscene;
            GameEvents.MoneyChanged += OnMoney;
            GameEvents.GameEnded += OnGameEnded;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNight;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CutsceneStarted -= OnCutscene;
            GameEvents.MoneyChanged -= OnMoney;
            GameEvents.GameEnded -= OnGameEnded;
        }

        private void OnNight(int night) { _nights = Mathf.Max(_nights, night); _lastMoney = 0; }
        private void OnDecision(CustomerData c, Decision d) { if (d == Decision.Serve) _served++; else _refused++; }
        private void OnCutscene(CutsceneData c) { if (c != null && c.IsBad) _bad++; }

        private void OnMoney(int money)
        {
            if (money > _lastMoney) _earned += money - _lastMoney;   // uang direset tiap malam, jadi jumlahkan kenaikannya
            _lastMoney = money;
        }

        private void OnGameEnded(EndingId id) => StartCoroutine(Play());

        private IEnumerator Play()
        {
            // sembunyikan semua dulu; EndingScreen menyalakan panel yang benar di frame yang sama
            foreach (var p in _panels) if (p != null) { p.color = _titleColor; p.alpha = 0f; }
            if (_stats != null) { _stats.color = _statsColor; _stats.alpha = 0f; _stats.text = StatsText(); }
            if (_button != null) { _button.alpha = 0f; _button.interactable = false; _button.blocksRaycasts = false; }
            yield return null;

            TMP_Text title = null;
            foreach (var p in _panels) if (p != null && p.gameObject.activeInHierarchy) title = p;

            yield return Wait(_titleDelay);
            if (title != null) yield return SimpleTween.Run(_titleFade, null, t => title.alpha = t);
            yield return Wait(_statsDelay);
            if (_stats != null) yield return SimpleTween.Run(_statsFade, null, t => _stats.alpha = t);
            yield return Wait(_buttonDelay);
            if (_button != null)
            {
                yield return SimpleTween.Run(_buttonFade, null, t => _button.alpha = t);
                _button.interactable = true;
                _button.blocksRaycasts = true;
            }
        }

        private static IEnumerator Wait(float s)
        {
            if (s > 0f) yield return new WaitForSeconds(s);
        }

        private string StatsText()
        {
            string money = _earned.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
            return _nights + " malam  ·  " + _served + " dilayani  ·  " + _refused + " ditolak\n"
                 + _bad + " kejadian buruk  ·  uang terkumpul Rp " + money;
        }
    }
}
