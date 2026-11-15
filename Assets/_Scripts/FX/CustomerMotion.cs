using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using WarungMadura.Core;
using Random = UnityEngine.Random;

namespace WarungMadura.FX
{
    /// <summary>
    /// Animasi pembeli (hanya visual, tidak menyentuh state gameplay):
    /// - Datang: siluet (frame Shadow) berjalan dari kiri/kanan (acak) ke tengah, menghadap depan,
    ///   lalu berganti (crossfade) ke sprite pembeli yang naik sedikit.
    /// - Diam: pembeli "bernapas" naik-turun 1 pixel.
    /// - Pergi: CustomerView langsung menyembunyikan sprite, jadi dipakai salinan (ghost) yang
    ///   memudar ke siluet, lalu siluet berjalan keluar ke kiri/kanan. Ditolak/kesal = lebih cepat.
    /// Pasang di objek terpisah; isi _customer dengan objek yang punya CustomerView.
    /// Siluet dan ghost meniru Mask Interaction sprite pembeli (dipotong Sprite Mask etalase).
    /// </summary>
    public class CustomerMotion : MonoBehaviour
    {
        [Header("Pembeli (objek CustomerView)")]
        [SerializeField] private Transform _customer;
        [Tooltip("Sprite pembeli; kosong = ambil semua SpriteRenderer anak _customer.")]
        [SerializeField] private SpriteRenderer[] _parts;
        [Tooltip("Bagian yang dipakai sebagai acuan posisi siluet (biasanya Body).")]
        [SerializeField] private SpriteRenderer _anchor;

        [Header("Frame siluet")]
        [SerializeField] private Sprite[] _sideWalk;      // Shadow8..14, jalan menyamping
        [SerializeField] private Sprite[] _frontWalk;     // Shadow1..7, jalan menghadap depan
        [Tooltip("Centang bila frame jalan-samping menghadap ke kanan.")]
        [SerializeField] private bool _sideFacesRight = true;
        [SerializeField] private float _fps = 10f;
        [SerializeField] private Color _shadowColor = new Color(0f, 0f, 0f, 0.9f);
        [SerializeField] private string _sortingLayer = "Customer";

        [Header("Datang")]
        [Tooltip("Jarak X (unit) titik mulai/akhir jalan dari tengah.")]
        [SerializeField] private float _walkDistance = 4.2f;
        [SerializeField] private float _walkInTime = 1.1f;
        [SerializeField] private float _frontTime = 0.35f;
        [SerializeField] private float _crossfadeIn = 0.25f;
        [Tooltip("Pembeli muncul dari sekian unit di bawah posisi aslinya.")]
        [SerializeField] private float _riseFrom = 0.12f;
        [Tooltip("Dipanggil saat pembeli mulai terlihat (awal crossfade dari siluet). " +
                 "Dipakai untuk memunculkan dialog dan suara pembeli.")]
        [SerializeField] private UnityEvent _onShown;

        [Header("Diam")]
        [SerializeField] private int _bobPixels = 1;
        [SerializeField] private float _bobPeriod = 1.4f;

        [Header("Pergi")]
        [SerializeField] private float _crossfadeOut = 0.2f;
        [SerializeField] private float _walkOutTime = 1.0f;
        [SerializeField] private float _walkOutTimeAngry = 0.6f;

        [Header("Pixel")]
        [SerializeField] private float _pixelsPerUnit = 50f;

        private Vector3 _basePos;
        private bool _idle;
        private float _idleClock;
        private Coroutine _arrive;
        private SpriteRenderer _arriveShadow, _leaveShadow;
        private SpriteRenderer[] _ghost;
        private Transform _ghostRoot;
        private Coroutine _leave;

        private void Awake()
        {
            if (_customer == null) { enabled = false; return; }
            if (_parts == null || _parts.Length == 0) _parts = _customer.GetComponentsInChildren<SpriteRenderer>(true);
            if (_anchor == null && _parts.Length > 0) _anchor = _parts[0];
            _basePos = _customer.localPosition;
            _arriveShadow = CreateShadow("Shadow_Datang");
            _leaveShadow = CreateShadow("Shadow_Pergi");

            _ghostRoot = new GameObject("Ghost_Pergi").transform;
            _ghostRoot.SetParent(transform, false);
            _ghost = new SpriteRenderer[_parts.Length];
            for (int i = 0; i < _parts.Length; i++)
            {
                var g = new GameObject(_parts[i].name).AddComponent<SpriteRenderer>();
                g.transform.SetParent(_ghostRoot, false);
                g.sortingLayerName = _parts[i].sortingLayerName;
                g.sortingOrder = _parts[i].sortingOrder;
                g.maskInteraction = _parts[i].maskInteraction;   // ikut terpotong di batas etalase
                g.sharedMaterial = _parts[i].sharedMaterial;     // ikut kena cahaya 2D (Sprite-Lit)
                g.enabled = false;
                _ghost[i] = g;
            }
        }

        private SpriteRenderer CreateShadow(string name)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sortingLayerName = _sortingLayer;
            sr.sortingOrder = -1;
            sr.maskInteraction = _anchor != null ? _anchor.maskInteraction : SpriteMaskInteraction.None;
            if (_anchor != null) sr.sharedMaterial = _anchor.sharedMaterial;
            sr.color = _shadowColor;
            sr.enabled = false;
            return sr;
        }

        private void OnEnable()
        {
            GameEvents.CustomerArrived += OnArrived;
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerLeftImpatient += OnLeft;
        }

        private void OnDisable()
        {
            GameEvents.CustomerArrived -= OnArrived;
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerLeftImpatient -= OnLeft;
        }

        // ---------- Diam ----------

        private void Update()
        {
            if (!_idle || _customer == null) return;
            _idleClock += Time.deltaTime;
            // naik 1 pixel di separuh siklus: langkah tegas, bukan geser halus, supaya pixel tidak bergetar
            float phase = Mathf.Repeat(_idleClock / Mathf.Max(0.1f, _bobPeriod), 1f);
            float y = phase < 0.5f ? 0f : _bobPixels / _pixelsPerUnit;
            _customer.localPosition = _basePos + new Vector3(0f, y, 0f);
        }

        // ---------- Datang ----------

        private void OnArrived(CustomerData c)
        {
            if (_customer == null) return;
            if (_arrive != null) StopCoroutine(_arrive);
            _arrive = StartCoroutine(Arrive());
        }

        private IEnumerator Arrive()
        {
            _idle = false;
            _customer.localPosition = _basePos;
            SetPartsAlpha(0f);

            float dir = Random.value < 0.5f ? -1f : 1f;           // -1 = datang dari kiri
            Vector3 center = ShadowCenter();
            Vector3 start = center + new Vector3(dir * _walkDistance, 0f, 0f);

            // jalan menyamping ke tengah; menghadap arah gerak (ke tengah = -dir)
            _arriveShadow.flipX = FlipFor(-dir);
            _arriveShadow.enabled = true;
            float t = 0f;
            while (t < _walkInTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _walkInTime);
                _arriveShadow.transform.position = Snap(Vector3.Lerp(start, center, Mathf.SmoothStep(0f, 1f, k)));
                _arriveShadow.sprite = Frame(_sideWalk, t);
                SetAlpha(_arriveShadow, _shadowColor.a * Mathf.Clamp01(k / 0.2f));   // muncul dari gelap
                yield return null;
            }

            // menghadap depan sebentar
            _arriveShadow.flipX = false;
            _arriveShadow.transform.position = Snap(center);
            t = 0f;
            while (t < _frontTime)
            {
                t += Time.deltaTime;
                _arriveShadow.sprite = Frame(_frontWalk, t);
                yield return null;
            }

            // pembeli mulai terlihat: dialog dan suara boleh muncul
            _onShown?.Invoke();

            // crossfade siluet -> pembeli, pembeli naik sedikit
            t = 0f;
            Vector3 low = _basePos - new Vector3(0f, _riseFrom, 0f);
            while (t < _crossfadeIn)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _crossfadeIn);
                SetPartsAlpha(k);
                SetAlpha(_arriveShadow, _shadowColor.a * (1f - k));
                _customer.localPosition = SnapLocal(Vector3.Lerp(low, _basePos, k));
                yield return null;
            }
            _arriveShadow.enabled = false;
            SetPartsAlpha(1f);
            _customer.localPosition = _basePos;
            _idleClock = 0f;
            _idle = true;
            _arrive = null;
        }

        // ---------- Pergi ----------

        private void OnDecision(CustomerData c, Decision d) => Leave(d == Decision.Refuse);
        private void OnLeft(CustomerData c) => Leave(true);

        private void Leave(bool hurried)
        {
            if (_customer == null) return;
            if (_arrive != null) { StopCoroutine(_arrive); _arrive = null; _arriveShadow.enabled = false; }
            _idle = false;
            float partsAlpha = _parts.Length > 0 ? _parts[0].color.a : 1f;
            _customer.localPosition = _basePos;
            SetPartsAlpha(1f);   // CustomerView sudah menyembunyikan sprite; warna dikembalikan untuk pembeli berikutnya

            // salin tampilan terakhir ke ghost
            _ghostRoot.position = _customer.position;
            for (int i = 0; i < _parts.Length; i++)
            {
                var src = _parts[i];
                var g = _ghost[i];
                g.sprite = src.sprite;
                g.flipX = src.flipX;
                g.transform.localPosition = src.transform.localPosition;
                g.transform.localScale = src.transform.localScale;
                g.color = new Color(1f, 1f, 1f, partsAlpha);
                g.enabled = src.sprite != null;
            }
            if (_leave != null) StopCoroutine(_leave);
            _leave = StartCoroutine(LeaveRoutine(hurried ? _walkOutTimeAngry : _walkOutTime, partsAlpha));
        }

        private IEnumerator LeaveRoutine(float walkTime, float fromAlpha)
        {
            float dir = Random.value < 0.5f ? -1f : 1f;   // arah keluar
            Vector3 center = ShadowCenter();
            Vector3 end = center + new Vector3(dir * _walkDistance, 0f, 0f);

            // crossfade ghost -> siluet
            _leaveShadow.flipX = FlipFor(dir);
            _leaveShadow.transform.position = Snap(center);
            _leaveShadow.sprite = _sideWalk != null && _sideWalk.Length > 0 ? _sideWalk[0] : null;
            _leaveShadow.enabled = true;
            float t = 0f;
            while (t < _crossfadeOut)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / _crossfadeOut);
                foreach (var g in _ghost) SetAlpha(g, fromAlpha * (1f - k));
                SetAlpha(_leaveShadow, _shadowColor.a * k);
                yield return null;
            }
            foreach (var g in _ghost) g.enabled = false;

            // jalan keluar
            t = 0f;
            while (t < walkTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / walkTime);
                _leaveShadow.transform.position = Snap(Vector3.Lerp(center, end, k * k));   // mulai pelan, makin cepat
                _leaveShadow.sprite = Frame(_sideWalk, t * (_walkOutTime / Mathf.Max(0.05f, walkTime)));
                SetAlpha(_leaveShadow, _shadowColor.a * Mathf.Clamp01((1f - k) / 0.2f));   // hilang ke gelap
                yield return null;
            }
            _leaveShadow.enabled = false;
            _leave = null;
        }

        // ---------- Bantuan ----------

        private Vector3 ShadowCenter() =>
            _anchor != null ? _customer.position + (_anchor.transform.position - _customer.position) : _customer.position;

        private bool FlipFor(float moveDir)
        {
            bool movingRight = moveDir > 0f;
            return movingRight != _sideFacesRight;
        }

        private Sprite Frame(Sprite[] frames, float time)
        {
            if (frames == null || frames.Length == 0) return null;
            int i = Mathf.FloorToInt(time * _fps) % frames.Length;
            return frames[i];
        }

        private void SetPartsAlpha(float a)
        {
            foreach (var p in _parts) if (p != null) SetAlpha(p, a);
        }

        private static void SetAlpha(SpriteRenderer sr, float a)
        {
            var c = sr.color;
            c.a = a;
            sr.color = c;
        }

        private Vector3 Snap(Vector3 p)
        {
            float u = 1f / _pixelsPerUnit;
            return new Vector3(Mathf.Round(p.x / u) * u, Mathf.Round(p.y / u) * u, p.z);
        }

        private Vector3 SnapLocal(Vector3 p) => Snap(p);
    }
}
