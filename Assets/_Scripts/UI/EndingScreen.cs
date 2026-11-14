using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.UI
{
    /// <summary>
    /// Menyalakan panel ending yang cocok; isi panel (teks, gambar) dibuat UI/UX di prefab.
    /// Pasang di objek yang selalu aktif (bukan di _root).
    /// </summary>
    public class EndingScreen : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public EndingId Id;
            public GameObject Panel;
        }

        [SerializeField] private GameObject _root;
        [SerializeField] private Entry[] _entries;
        [SerializeField] private Button _toMenu;
        [SerializeField] private string _sceneName = "Menu";   // restart = muat ulang scene

        private void Awake()
        {
            _root.SetActive(false);
            _toMenu.onClick.AddListener(() => SceneManager.LoadScene(_sceneName));
        }

        private void OnEnable() => GameEvents.GameEnded += OnGameEnded;
        private void OnDisable() => GameEvents.GameEnded -= OnGameEnded;

        private void OnGameEnded(EndingId id)
        {
            foreach (var e in _entries) e.Panel.SetActive(e.Id == id);
            _root.SetActive(true);
        }
    }
}
