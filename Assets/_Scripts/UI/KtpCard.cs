using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.UI
{
    /// <summary>
    /// Menampilkan kartu KTP, atau jawaban "nggak bawa" jika pembeli tidak punya.
    /// Pasang di objek yang selalu aktif (bukan di _card), supaya tetap mendengar event.
    /// </summary>
    public class KtpCard : MonoBehaviour
    {
        [SerializeField] private GameConfig _config;
        [SerializeField] private GameObject _card;
        // Umur sengaja tidak ditampilkan: pemain menghitung sendiri dari tanggal lahir.
        [SerializeField] private TMP_Text _name, _birth, _address;
        [SerializeField] private Image _photo;
        [SerializeField] private GameObject _noKtpRoot;
        [SerializeField] private TMP_Text _noKtpLine;

        private void Awake() => Hide();

        private void OnEnable()
        {
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.CustomerArrived += OnCustomerChanged;
            GameEvents.CustomerLeftImpatient += OnCustomerChanged;
            GameEvents.DecisionMade += OnDecision;
        }

        private void OnDisable()
        {
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.CustomerArrived -= OnCustomerChanged;
            GameEvents.CustomerLeftImpatient -= OnCustomerChanged;
            GameEvents.DecisionMade -= OnDecision;
        }

        private void OnInspected(CustomerData c, InspectTool tool)
        {
            if (tool != InspectTool.KTP) return;
            _card.SetActive(c.HasKTP);
            _noKtpRoot.SetActive(!c.HasKTP);
            if (!c.HasKTP)
            {
                _noKtpLine.text = _config.NoKtpLine;
                return;
            }
            _name.text = c.KtpName;
            _birth.text = c.KtpBirth;
            _address.text = c.KtpAddress;
            _photo.sprite = c.KtpPhoto;
            _photo.enabled = c.KtpPhoto != null;
        }

        private void OnCustomerChanged(CustomerData c) => Hide();
        private void OnDecision(CustomerData c, Decision d) => Hide();

        private void Hide()
        {
            _card.SetActive(false);
            _noKtpRoot.SetActive(false);
        }
    }
}
