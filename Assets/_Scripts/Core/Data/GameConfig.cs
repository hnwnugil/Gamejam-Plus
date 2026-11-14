using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Warung Madura/Game Config")]
    public class GameConfig : ScriptableObject
    {
        public float PatienceSeconds = 20f;        // <= 0 = sabar tanpa batas (jalur potong fitur #1)
        public float InspectPatienceCost = 3f;     // detik per pemeriksaan
        public float AskPatienceCost = 2f;         // detik per pertanyaan ke pembeli
        public int BadCutsceneThreshold = 3;
        public int MaxDepositFailures = 2;

        [Header("Tempo (AGENTS §6.8)")]
        public float NightIntroSeconds = 2f;       // tampil "Malam N" sebelum pembeli pertama
        public float CustomerGapSeconds = 0.75f;   // ruang animasi keluar/masuk pembeli
        [Range(0f, 1f)] public float AngryPatience01 = 0.3f;   // di bawah ini ekspresi marah

        [Header("Teks")]
        [TextArea] public string NoKtpLine;        // jawaban pembeli tanpa KTP
    }
}
