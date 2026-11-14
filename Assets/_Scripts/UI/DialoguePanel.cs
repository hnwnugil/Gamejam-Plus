using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.UI
{
    /// <summary>
    /// Tombol pilihan tanya-jawab. Jumlah tombol di prefab = jumlah pilihan maksimum yang tampil;
    /// tombol berlebih disembunyikan. Jawaban pembeli ditulis ke _customerLine (boleh label yang
    /// sama dengan teks permintaan di HUD, supaya jawaban menggantikan kalimat pembuka).
    /// </summary>
    public class DialoguePanel : MonoBehaviour
    {
        [SerializeField] private GameManager _game;
        [SerializeField] private Button[] _choiceButtons;   // tiap tombol punya TMP_Text di anaknya
        [SerializeField] private TMP_Text _customerLine;

        private TMP_Text[] _labels;

        private void Awake()
        {
            _labels = new TMP_Text[_choiceButtons.Length];
            for (int i = 0; i < _choiceButtons.Length; i++)
            {
                int index = i;
                _labels[i] = _choiceButtons[i].GetComponentInChildren<TMP_Text>(true);
                _choiceButtons[i].onClick.AddListener(() => OnClick(index));
            }
            Refresh();
        }

        private void OnEnable()
        {
            GameEvents.CustomerArrived += OnCustomer;
            GameEvents.CustomerLeftImpatient += OnCustomer;
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerAnswered += OnAnswered;
            GameEvents.PhoneAppOpened += OnAppOpened;
        }

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnCustomer;
            GameEvents.CustomerLeftImpatient -= OnCustomer;
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerAnswered -= OnAnswered;
            GameEvents.PhoneAppOpened -= OnAppOpened;
        }

        private void OnCustomer(CustomerData c) => Refresh();
        private void OnInspected(CustomerData c, InspectTool tool) => Refresh();
        private void OnDecision(CustomerData c, Decision d) => Refresh();
        private void OnAppOpened(CustomerData c, PhoneApp app) => Refresh();

        private void OnAnswered(CustomerData c, DialogueNode answer)
        {
            _customerLine.text = answer.CustomerLine;
            Refresh();
        }

        private void OnClick(int index)
        {
            var choices = _game.Choices;
            if (index < choices.Count) _game.Ask(choices[index]);
        }

        private void Refresh()
        {
            var choices = _game.Choices;
            for (int i = 0; i < _choiceButtons.Length; i++)
            {
                bool show = i < choices.Count;
                _choiceButtons[i].gameObject.SetActive(show);
                if (show) _labels[i].text = choices[i].PlayerLine;
            }
        }
    }
}
