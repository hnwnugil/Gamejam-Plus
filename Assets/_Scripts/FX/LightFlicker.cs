using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace WarungMadura.FX
{
    /// <summary>
    /// Lampu neon warung berkedip: intensitas Light2D bergoyang halus dengan Perlin noise,
    /// sesekali padam sesaat (seperti neon tua). Tidak menyentuh state gameplay.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class LightFlicker : MonoBehaviour
    {
        [Tooltip("Goyangan halus, sebagai bagian dari intensitas dasar (0.1 = +-10%).")]
        [SerializeField, Range(0f, 0.5f)] private float _noiseAmount = 0.08f;
        [SerializeField] private float _noiseSpeed = 2.5f;

        [Header("Padam sesaat")]
        [Tooltip("Rata-rata berapa kali per detik lampu padam sesaat.")]
        [SerializeField, Range(0f, 2f)] private float _dropoutsPerSecond = 0.12f;
        [SerializeField] private Vector2 _dropoutDuration = new Vector2(0.04f, 0.12f);
        [Tooltip("Intensitas saat padam, sebagai bagian dari intensitas dasar.")]
        [SerializeField, Range(0f, 1f)] private float _dropoutLevel = 0.25f;
        [Tooltip("Padam bisa terjadi 1-3 kali beruntun (kedip-kedip).")]
        [SerializeField] private int _maxBurst = 3;

        private Light2D _light;
        private float _base;
        private float _seed;
        private float _dropoutUntil;
        private int _burstLeft;
        private float _nextBurstAt;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _base = _light.intensity;
            _seed = Random.value * 100f;
        }

        private void OnDisable()
        {
            if (_light != null) _light.intensity = _base;
        }

        private void Update()
        {
            float now = Time.time;

            // mulai rangkaian padam secara acak
            if (_burstLeft == 0 && now >= _dropoutUntil && Random.value < _dropoutsPerSecond * Time.deltaTime)
            {
                _burstLeft = Random.Range(1, Mathf.Max(1, _maxBurst) + 1);
                _nextBurstAt = now;
            }
            if (_burstLeft > 0 && now >= _nextBurstAt && now >= _dropoutUntil)
            {
                float d = Random.Range(_dropoutDuration.x, _dropoutDuration.y);
                _dropoutUntil = now + d;
                _nextBurstAt = _dropoutUntil + Random.Range(0.03f, 0.09f);   // jeda antar kedip
                _burstLeft--;
            }

            float noise = (Mathf.PerlinNoise(_seed, now * _noiseSpeed) - 0.5f) * 2f * _noiseAmount;
            float level = now < _dropoutUntil ? _dropoutLevel : 1f + noise;
            _light.intensity = _base * level;
        }
    }
}
