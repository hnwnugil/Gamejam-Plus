using UnityEngine;

namespace WarungMadura.Gameplay.Customers
{
    /// <summary>Hitung mundur kesabaran. Durasi <= 0 berarti sabar tanpa batas (potong fitur #1).</summary>
    public sealed class PatienceTimer
    {
        private float _max, _left;

        public void Start(float seconds) { _max = seconds; _left = seconds; }
        public void Tick(float dt)       { if (_max > 0f) _left -= dt; }
        public void Spend(float seconds) { if (_max > 0f) _left -= seconds; }

        public bool IsEmpty  => _max > 0f && _left <= 0f;
        public float Value01 => _max > 0f ? Mathf.Clamp01(_left / _max) : 1f;
    }
}
