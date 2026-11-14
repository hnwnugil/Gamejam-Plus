using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WarungMadura.UI
{
    /// <summary>Tombol Mulai. Klik ini juga yang membuka izin audio di WebGL.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _start;
        [SerializeField] private string _sceneName = "Main";

        private void Awake() => _start.onClick.AddListener(() => SceneManager.LoadScene(_sceneName));
    }
}
