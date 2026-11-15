using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.UI
{
    /// <summary>
    /// Binding HUD: tombol → GameManager, event → label. Tanpa aturan game; GameManager tetap
    /// menolak aksi yang tidak sah, tombol dimatikan hanya supaya pemain tidak bingung.
    /// Label statis ("Malam", "Rp") ada di prefab, bukan di kode.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [SerializeField] private GameManager _game;
        [SerializeField] private GameConfig _config;
        [SerializeField] private Button _serve, _refuse, _ktp, _phone;
        [SerializeField] private TMP_Text _money, _nightNumber, _request;
        [SerializeField] private GameObject _requestRoot, _patienceRoot;
        [SerializeField] private Image _patienceFill;   // Image Type = Filled

        private void Awake()
        {
            _serve.onClick.AddListener(_game.Serve);
            _refuse.onClick.AddListener(_game.Refuse);
            _ktp.onClick.AddListener(() => _game.Inspect(InspectTool.KTP));
            _phone.onClick.AddListener(() => _game.Inspect(InspectTool.Phone));
            ShowCustomer(null);
        }

        private void OnEnable()
        {
            GameEvents.NightStarted += OnNightStarted;
            GameEvents.MoneyChanged += OnMoneyChanged;
            GameEvents.CustomerArrived += ShowCustomer;
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerLeftImpatient += OnLeft;
            GameEvents.ShiftEnded += OnShiftEnded;
        }

        private void OnDisable()
        {
            GameEvents.NightStarted -= OnNightStarted;
            GameEvents.MoneyChanged -= OnMoneyChanged;
            GameEvents.CustomerArrived -= ShowCustomer;
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerLeftImpatient -= OnLeft;
            GameEvents.ShiftEnded -= OnShiftEnded;
        }

        private void Update()
        {
            if (_patienceRoot.activeSelf) _patienceFill.fillAmount = _game.Patience01;
        }

        private void OnNightStarted(int night) => _nightNumber.text = night.ToString();
        private void OnMoneyChanged(int money) => _money.text = MoneyText.Format(money);
        private void OnShiftEnded() => _requestRoot.SetActive(false);

        // Ucapan reaksi tetap tampil selama jeda CustomerGapSeconds, sampai pembeli berikutnya datang.
        private void OnDecision(CustomerData c, Decision d)
        {
            ShowCustomer(null);
            string line = d == Decision.Serve ? c.ServeLine : c.RefuseLine;
            if (string.IsNullOrEmpty(line)) return;
            _request.text = line;
            _requestRoot.SetActive(true);
        }
        private void OnLeft(CustomerData c) => ShowCustomer(null);

        private void OnInspected(CustomerData c, InspectTool tool)
        {
            // Tiap alat hanya sekali per pembeli.
            (tool == InspectTool.KTP ? _ktp : _phone).interactable = false;
        }

        private void ShowCustomer(CustomerData c)
        {
            bool has = c != null;
            _serve.interactable = _refuse.interactable = _ktp.interactable = has;
            _phone.interactable = has && c.PhoneScreen != null;   // HP hanya untuk top-up
            _requestRoot.SetActive(has);
            _patienceRoot.SetActive(has && c.HasPatienceTimer && _config.PatienceSeconds > 0f);
            if (has) _request.text = c.RequestText;
        }
    }
}
