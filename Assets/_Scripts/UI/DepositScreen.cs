using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.UI
{
    /// <summary>Layar setoran. Pasang di objek yang selalu aktif (bukan di _root).</summary>
    public class DepositScreen : MonoBehaviour
    {
        [SerializeField] private GameManager _game;
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _money, _target;
        [SerializeField] private GameObject _successPanel, _failPanel;
        [SerializeField] private Button _continue;

        private void Awake()
        {
            _root.SetActive(false);
            _continue.onClick.AddListener(OnContinue);
        }

        private void OnEnable() => GameEvents.DepositResolved += OnResolved;
        private void OnDisable() => GameEvents.DepositResolved -= OnResolved;

        private void OnResolved(int money, int target, bool success)
        {
            _money.text = MoneyText.Format(money);
            _target.text = MoneyText.Format(target);
            _successPanel.SetActive(success);
            _failPanel.SetActive(!success);
            _root.SetActive(true);
        }

        private void OnContinue()
        {
            _root.SetActive(false);
            _game.ContinueFromDeposit();
        }
    }
}
