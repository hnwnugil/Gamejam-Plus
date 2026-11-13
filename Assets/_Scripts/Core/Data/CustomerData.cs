using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "CUS_", menuName = "Warung Madura/Customer")]
    public class CustomerData : ScriptableObject
    {
        public string Id;
        public Sprite Body, Head, Outfit;          // modular, pivot sama
        public Sprite[] Expressions;               // 0 biasa, 1 curiga, 2 marah
        [TextArea] public string RequestText;
        public int Price;
        public bool HasKTP; public int KtpAge;     // < 18 tidak boleh beli rokok
        public UniformType Uniform;                // None, SD, SMP, SMA
        public Sprite PhoneScreen; public bool PhoneIsGambling;   // PhoneScreen != null = permintaan top-up
        public Decision CorrectDecision;           // hanya catatan konten, tidak dipakai menilai pemain
        public CutsceneData CutsceneOnServe, CutsceneOnRefuse;   // null = pembeli biasa
        public string[] FlagsOnServe, FlagsOnRefuse;
        public string[] RequiredFlags;             // muncul hanya jika semua flag ada
        public float VoicePitch = 1f;              // dipakai Tech Art
    }
}
