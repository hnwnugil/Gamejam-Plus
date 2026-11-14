using UnityEngine;
using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.Gameplay.Customers
{
    /// <summary>
    /// Menampilkan pembeli modular (pivot semua sprite sama) dan ekspresinya.
    /// Animasi masuk/keluar bukan urusan sini: Tech Art memakai event yang sama.
    /// </summary>
    public class CustomerView : MonoBehaviour
    {
        private const int Normal = 0, Suspicious = 1, Angry = 2;

        [SerializeField] private GameConfig _config;
        [SerializeField] private GameManager _game;
        [SerializeField] private SpriteRenderer _body, _head, _outfit, _expression;

        private CustomerData _shown;
        private int _expressionIndex;

        private void Awake() => SetVisible(false);

        private void OnEnable()
        {
            GameEvents.CustomerArrived += OnArrived;
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerLeftImpatient += OnLeft;
        }

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnArrived;
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerLeftImpatient -= OnLeft;
        }

        private void Update()
        {
            if (_shown != null && _expressionIndex != Angry && _game.Patience01 < _config.AngryPatience01)
                SetExpression(Angry);
        }

        private void OnArrived(CustomerData c)
        {
            _shown = c;
            _body.sprite = c.Body;
            _head.sprite = c.Head;
            _outfit.sprite = c.Outfit;
            _expression.sprite = null;   // jangan mewarisi wajah pembeli sebelumnya
            SetExpression(Normal);
            SetVisible(true);
        }

        private void OnInspected(CustomerData c, InspectTool _)
        {
            if (c == _shown && _expressionIndex == Normal) SetExpression(Suspicious);
        }

        private void OnDecision(CustomerData c, Decision _) => Hide();
        private void OnLeft(CustomerData c) => Hide();

        private void Hide()
        {
            _shown = null;
            SetVisible(false);
        }

        // Sprite ekspresi boleh belum ada (aset menyusul): tetap pakai wajah yang sedang tampil.
        private void SetExpression(int index)
        {
            _expressionIndex = index;
            var sprites = _shown.Expressions;
            if (sprites != null && index < sprites.Length && sprites[index] != null)
                _expression.sprite = sprites[index];
        }

        private void SetVisible(bool visible)
        {
            _body.enabled = _head.enabled = _outfit.enabled = _expression.enabled = visible;
        }
    }
}
