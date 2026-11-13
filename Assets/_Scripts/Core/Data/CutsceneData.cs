using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "CUT_", menuName = "Warung Madura/Cutscene")]
    public class CutsceneData : ScriptableObject
    {
        public Sprite Background, Character;       // null = layar hitam (jalur potong fitur #2)
        [TextArea] public string Caption;
        public float Duration = 3f;
        public bool IsBad;                         // dihitung untuk ending
        public AudioClip Stinger;
    }
}
