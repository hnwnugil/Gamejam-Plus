using UnityEngine;
using UnityEngine.UI;

namespace WarungMadura.FX
{
    /// <summary>
    /// Tombol Keluar di menu. Di WebGL tombol disembunyikan: game di browser tidak bisa
    /// menutup tab sendiri, jadi tombol yang tidak berfungsi lebih baik tidak ditampilkan.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuQuit : MonoBehaviour
    {
        private void Awake()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            gameObject.SetActive(false);
#else
            GetComponent<Button>().onClick.AddListener(Quit);
#endif
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
