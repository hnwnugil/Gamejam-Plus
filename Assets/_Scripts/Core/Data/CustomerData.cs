using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "CUS_", menuName = "Warung Madura/Customer")]
    public class CustomerData : ScriptableObject
    {
        public string Id;
        public Sprite Body, Head, Outfit;          // modular, pivot sama
        public Sprite[] Expressions;               // 0 biasa, 1 curiga, 2 marah
        [TextArea] public string RequestText;      // kalimat pembuka
        public int Price;
        public bool HasPatienceTimer;              // false = pembeli ini menunggu tanpa batas, bar kesabaran disembunyikan

        [Header("KTP")]
        public bool HasKTP;
        public int KtpAge;                         // catatan konten saja; pemain menghitung sendiri dari tanggal lahir
        public string KtpName;
        public string KtpBirth;                    // ditampilkan apa adanya, mis. "Sumenep, 12-03-2011"
        public string KtpAddress;
        public Sprite KtpPhoto;                    // boleh beda dengan wajah pembeli (KTP pinjaman)

        [Header("Penampilan")]
        public UniformType Uniform;                // None, SD, SMP, SMA

        [Header("HP")]
        public Sprite PhoneScreen;                 // wallpaper home; terisi = HP bisa diperiksa (permintaan top-up)
        public bool PhoneIsGambling;               // catatan konten saja
        public PhoneApp[] PhoneApps;

        [Header("Dialog")]
        public DialogueNode[] Dialogue;            // [0] = akar; kosong = pembeli tanpa tanya-jawab

        [Header("Akibat")]
        public Decision CorrectDecision;           // hanya catatan konten, tidak dipakai menilai pemain
        public CutsceneData CutsceneOnServe, CutsceneOnRefuse;   // null = pembeli biasa
        public string[] FlagsOnServe, FlagsOnRefuse;
        public string[] RequiredFlags;             // muncul hanya jika semua flag ada
        public string[] ForbiddenFlags;            // tidak muncul jika salah satu flag ada (varian kunjungan kembali)
        [TextArea] public string ServeLine, RefuseLine;   // ucapan pembeli setelah keputusan; boleh kosong
        public float VoicePitch = 1f;              // dipakai Tech Art
    }
}
