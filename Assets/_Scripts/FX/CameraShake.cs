using System.Collections;
using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Getar kamera singkat saat pemain menolak pembeli (DecisionMade = Refuse).
    /// Hanya menggeser posisi kamera sementara lalu mengembalikannya; tidak menyentuh state gameplay.
    /// Pixel art: getaran dibulatkan ke grid pixel supaya tidak terlihat "goyang halus".
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private Transform _target;              // kosong = Camera.main
        [SerializeField] private float _duration = 0.2f;
        [SerializeField] private float _amplitude = 0.06f;       // unit dunia; PPU 50 → 0.02 = 1 pixel
        [SerializeField] private AnimationCurve _falloff = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        [SerializeField] private bool _snapToPixel = true;
        [SerializeField] private float _pixelsPerUnit = 50f;

        private Coroutine _running;
        private Vector3 _rest;

        private void Awake()
        {
            if (_target == null && Camera.main != null) _target = Camera.main.transform;
        }

        private void OnEnable() => GameEvents.DecisionMade += OnDecision;

        private void OnDisable()
        {
            GameEvents.DecisionMade -= OnDecision;
            Stop();
        }

        private void OnDecision(CustomerData c, Decision d)
        {
            if (d == Decision.Refuse) Shake();
        }

        [ContextMenu("Shake")]
        public void Shake()
        {
            if (_target == null || !isActiveAndEnabled) return;
            Stop();                                   // getar baru menggantikan yang lama
            _rest = _target.localPosition;
            _running = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            // Kurva falloff berjalan 1 → 0, jadi getaran mengecil lalu berhenti tepat di posisi awal.
            yield return SimpleTween.Run(_duration, _falloff, strength =>
            {
                Vector2 o = Random.insideUnitCircle * (_amplitude * strength);
                if (_snapToPixel) { o.x = Snap(o.x); o.y = Snap(o.y); }
                _target.localPosition = _rest + (Vector3)o;
            });
            _target.localPosition = _rest;
            _running = null;
        }

        private void Stop()
        {
            if (_running == null) return;
            StopCoroutine(_running);
            _running = null;
            if (_target != null) _target.localPosition = _rest;
        }

        private float Snap(float v) => Mathf.Round(v * _pixelsPerUnit) / _pixelsPerUnit;
    }
}