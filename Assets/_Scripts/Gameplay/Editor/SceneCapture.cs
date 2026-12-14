using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WarungMadura.Gameplay.Editor
{
    public static class SceneCapture
    {
        // Di luar Assets/ supaya tidak di-import Unity dan tidak ikut masuk build.
        private const string Folder = "Screenshots";
        private const uint Width = 1920, Height = 1080;

        [MenuItem("Tools/Capture Scene %#k")]
        private static void Capture()
        {
            Directory.CreateDirectory(Folder);
            var path = $"{Folder}/{SceneManager.GetActiveScene().name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            // Pengali CaptureScreenshot hanya bilangan bulat, jadi tidak bisa tepat 1920x1080 dari Game view
            // berukuran bebas. Resolusi render Game view-nya yang dikunci.
            PlayModeWindow.SetCustomRenderingResolution(Width, Height, $"Capture {Width}x{Height}");

            // Mengambil Game view apa adanya (termasuk Canvas overlay), yang tidak ikut jika me-render kamera ke RenderTexture.
            ScreenCapture.CaptureScreenshot(path);

            // Di luar Play mode Game view tidak repaint sendiri, jadi file tidak akan pernah ditulis tanpa ini.
            EditorApplication.ExecuteMenuItem("Window/General/Game");
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

            Debug.Log($"Scene tersimpan: {Path.GetFullPath(path)}");
        }
    }
}
