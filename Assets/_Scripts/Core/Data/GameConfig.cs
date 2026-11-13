using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Warung Madura/Game Config")]
    public class GameConfig : ScriptableObject
    {
        public float PatienceSeconds = 20f;        // <= 0 = sabar tanpa batas (jalur potong fitur #1)
        public float InspectPatienceCost = 3f;     // detik per pemeriksaan
        public int BadCutsceneThreshold = 3;
        public int MaxDepositFailures = 2;
    }
}
