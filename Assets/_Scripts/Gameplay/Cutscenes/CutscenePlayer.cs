using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WarungMadura.Core;

namespace WarungMadura.Gameplay.Cutscenes
{
    /// <summary>
    /// Memutar cutscene berurutan. Komponen ini harus berada DI LUAR _root, karena _root
    /// dinonaktifkan dan coroutine berhenti jika GameObject-nya mati.
    /// Audio (Stinger) bukan urusan sini: Tech Art memutarnya dari CutsceneStarted.
    /// </summary>
    public class CutscenePlayer : MonoBehaviour
    {
        [SerializeField] private GameObject _root;        // panel berlatar hitam
        [SerializeField] private Image _background;
        [SerializeField] private Image _character;
        [SerializeField] private TMP_Text _caption;

        private void Awake() => _root.SetActive(false);

        public void Play(IReadOnlyList<CutsceneData> list, Action onDone) => StartCoroutine(Run(list, onDone));

        private IEnumerator Run(IReadOnlyList<CutsceneData> list, Action onDone)
        {
            _root.SetActive(true);
            foreach (var c in list)
            {
                Show(_background, c.Background);
                Show(_character, c.Character);
                _caption.text = c.Caption;
                GameEvents.RaiseCutsceneStarted(c);
                yield return new WaitForSeconds(c.Duration);
                GameEvents.RaiseCutsceneEnded(c);
            }
            _root.SetActive(false);
            onDone();
        }

        // Sprite kosong = gambar disembunyikan, tinggal latar hitam + kalimat (potong fitur #2).
        private static void Show(Image img, Sprite sprite)
        {
            img.sprite = sprite;
            img.enabled = sprite != null;
        }
    }
}
