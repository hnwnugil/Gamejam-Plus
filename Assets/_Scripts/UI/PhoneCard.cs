using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.UI
{
    /// <summary>
    /// Layar HP pembeli: home (wallpaper + ikon aplikasi) dan layar aplikasi yang dibuka.
    /// Jumlah tombol di prefab = jumlah aplikasi maksimum; tombol berlebih disembunyikan.
    /// Pasang di objek yang selalu aktif (bukan di _card).
    /// </summary>
    public class PhoneCard : MonoBehaviour
    {
        [SerializeField] private GameManager _game;
        [SerializeField] private GameObject _card;
        [SerializeField] private Image _screen;
        [SerializeField] private Button[] _appButtons;   // ikon = Image tombol, label = TMP_Text di anaknya
        [SerializeField] private GameObject _appRoot;    // layar aplikasi, menutupi home
        [SerializeField] private Image _appScreen;
        [SerializeField] private TMP_Text _appText;
        [SerializeField] private Button _appBack;

        private TMP_Text[] _labels;
        private PhoneApp[] _apps;

        private void Awake()
        {
            _labels = new TMP_Text[_appButtons.Length];
            for (int i = 0; i < _appButtons.Length; i++)
            {
                int index = i;
                _labels[i] = _appButtons[i].GetComponentInChildren<TMP_Text>(true);
                _appButtons[i].onClick.AddListener(() => OnAppClicked(index));
            }
            _appBack.onClick.AddListener(() => _appRoot.SetActive(false));
            Hide();
        }

        private void OnEnable()
        {
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.PhoneAppOpened += OnAppOpened;
            GameEvents.CustomerArrived += OnCustomerChanged;
            GameEvents.CustomerLeftImpatient += OnCustomerChanged;
            GameEvents.DecisionMade += OnDecision;
        }

        private void OnDisable()
        {
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.PhoneAppOpened -= OnAppOpened;
            GameEvents.CustomerArrived -= OnCustomerChanged;
            GameEvents.CustomerLeftImpatient -= OnCustomerChanged;
            GameEvents.DecisionMade -= OnDecision;
        }

        private void OnInspected(CustomerData c, InspectTool tool)
        {
            if (tool != InspectTool.Phone) return;
            _screen.sprite = c.PhoneScreen;
            _apps = c.PhoneApps;
            int count = _apps != null ? _apps.Length : 0;
            for (int i = 0; i < _appButtons.Length; i++)
            {
                bool show = i < count;
                _appButtons[i].gameObject.SetActive(show);
                if (!show) continue;
                _appButtons[i].image.sprite = _apps[i].Icon;
                if (_labels[i] != null) _labels[i].text = _apps[i].Label;
            }
            _appRoot.SetActive(false);
            _card.SetActive(true);
        }

        private void OnAppClicked(int index)
        {
            if (_apps != null && index < _apps.Length) _game.OpenPhoneApp(_apps[index]);
        }

        private void OnAppOpened(CustomerData c, PhoneApp app)
        {
            _appScreen.sprite = app.Screen;
            _appScreen.enabled = app.Screen != null;
            _appText.text = app.ScreenText;
            _appRoot.SetActive(true);
        }

        private void OnCustomerChanged(CustomerData c) => Hide();
        private void OnDecision(CustomerData c, Decision d) => Hide();

        private void Hide()
        {
            _card.SetActive(false);
            _appRoot.SetActive(false);
        }
    }
}
