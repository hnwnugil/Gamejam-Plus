using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.Audio
{
    /// <summary>
    /// SFX yang dipicu event gameplay: layani, tolak, inspeksi KTP/HP, buka aplikasi HP,
    /// pembeli pergi. Hanya memutar suara; tidak menyentuh state gameplay.
    /// Pitch diacak sedikit supaya suara yang sering diulang tidak terdengar seperti mesin.
    /// </summary>
    public class GameplaySfx : MonoBehaviour
    {
        [SerializeField] private AudioManager _audio;

        [Header("Layani")]
        [SerializeField] private AudioClip _cashDrawer;     // SFX_LaciUang
        [SerializeField] private AudioClip _plasticBag;     // SFX_KantongPlastik
        [Header("Tolak")]
        [SerializeField] private AudioClip _refuse;         // SFX_Tolak
        [Header("Inspeksi")]
        [SerializeField] private AudioClip _ktpShow;        // SFX_KartuMuncul
        [SerializeField] private AudioClip _phoneShow;      // SFX_HPMuncul
        [SerializeField] private AudioClip _phoneAppOpen;   // SFX_HPTap
        [Header("Pembeli pergi (opsional)")]
        [SerializeField] private AudioClip _customerLeft;
        [Header("Variasi")]
        [SerializeField, Range(0f, 0.2f)] private float _pitchJitter = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        private void OnEnable()
        {
            GameEvents.DecisionMade += OnDecision;
            GameEvents.CustomerInspected += OnInspected;
            GameEvents.PhoneAppOpened += OnAppOpened;
            GameEvents.CustomerLeftImpatient += OnLeft;
        }

        private void OnDisable()
        {
            GameEvents.DecisionMade -= OnDecision;
            GameEvents.CustomerInspected -= OnInspected;
            GameEvents.PhoneAppOpened -= OnAppOpened;
            GameEvents.CustomerLeftImpatient -= OnLeft;
        }

        private void OnDecision(CustomerData c, Decision d)
        {
            if (d == Decision.Serve)
            {
                Play(_cashDrawer);
                Play(_plasticBag);
            }
            else
            {
                Play(_refuse);
            }
        }

        private void OnInspected(CustomerData c, InspectTool tool) =>
            Play(tool == InspectTool.KTP ? _ktpShow : _phoneShow);

        private void OnAppOpened(CustomerData c, PhoneApp app) => Play(_phoneAppOpen);

        private void OnLeft(CustomerData c) => Play(_customerLeft);

        private void Play(AudioClip clip)
        {
            if (_audio == null) return;
            _audio.PlaySfx(clip, _volume, 1f + Random.Range(-_pitchJitter, _pitchJitter));
        }
    }
}