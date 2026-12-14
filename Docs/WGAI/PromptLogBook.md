# AI Prompt Log Book — *The Maduras*

**Project Generative AI for Game** · Kelompok: `[ISI]` · Tanggal: `[ISI]`

| | |
|---|---|
| Game | *The Maduras* (Warung Madura): decision sim 2D ala *Papers, Please* |
| Engine | Unity 6 (`6000.6.0f1`), URP 2D Renderer, build WebGL + Windows |
| Repositori | https://github.com/hnwnugil/Gamejam-Plus/ |
| Build | https://nugil.itch.io/the-maduras |
| Playlist | `[ISI link YouTube]` |

| Peran | Nama |
|---|---|
| Programmer | Hilmi Nugraha Wirasaputra |
| Musik | M. Farrel Dwi Aditra |
| 2D Artist | Tegar Rachmadi |

---

## 1. Daftar tools AI

Syarat proyek: minimal 3 dari 4 bagian (a–d).

| Bagian | Tool | Dipakai untuk | Oleh |
|---|---|---|---|
| **(a) Visual Assets** | **ChatGPT (GPT Image)** | Gambar **referensi** untuk sprite pembeli, background warung, ilustrasi cutscene, dan elemen UI (KTP, layar HP, tombol). Hasilnya **di-tracing ulang** oleh artist menjadi pixel art | Tegar (2D Artist) |
| **(b) Narrative & Dialogues** | **Claude** (chat) | Naskah dialog 3 lapis per pembeli, jadwal kedatangan dan flag lintas malam, kalimat cutscene, press kit (Claude) | Hilmi (Programmer) |
| **(c) Audio & Atmosphere** | **ElevenLabs Sound Effects**, **Suno** | SFX (laci uang, kantong plastik, KTP, HP getar, tolak), ambience loop (jangkrik, kipas, dengung lampu), voice babble 6 karakter (ElevenLabs); musik radio dangdut koplo dan jingle akhir malam (Suno) | Farrel (Musik) |
| **(d) Code & Shader Assistant** | **Claude Code** (CLI) + **MCP for Unity** | Arsitektur assembly, state machine `GameManager`, aturan keputusan/ending, EditMode test, debugging di Editor, skrip editor capture layar | Programmer |

Keempat bagian (a–d) memakai GenAI.

### Pipeline

```
Ide + tema jam ──► LLM (GDD, AGENTS.md, naskah dialog)
                       │
          ┌────────────┼──────────────────┐
          ▼            ▼                  ▼
   Image AI (a)   ScriptableObject    Claude Code (d)
   → referensi →  (.asset via Inspector) → kode + test
   tracing artist       │                  │
          └──────► Unity (Sprite Atlas, Prefab, Main.unity) ◄── Audio AI (c) → potong/loop/normalisasi
                                   │
                               Build WebGL → itch.io
```

---

## 2. Initial prompt vs final refined prompt

### 2.1 Code — dokumen instruksi agen (`AGENTS.md`)

| | |
|---|---|
| **Initial** | `[ISI: prompt pertama, mis. "buatkan game warung madura mirip papers please di unity"]` |
| **Masalah** | Kode yang dihasilkan bercampur: logika, UI, dan efek dalam satu MonoBehaviour; event dipanggil dari mana-mana; angka di-hardcode. Tidak cocok untuk tim 4 orang yang bekerja paralel. |
| **Final** | File `AGENTS.md` (±600 baris) yang dibaca otomatis oleh Claude Code di setiap sesi. Isinya: batas wilayah tiap anggota tim, kontrak `GameEvents` yang tidak boleh diubah, definisi data, tabel state machine, urutan event, konvensi kode, dan urutan potong fitur. |
| **Hasil** | AI menulis kode yang mengikuti kontrak tim: Gameplay hanya mengirim event, efek, audio, dan UI hanya mendengar. 8 EditMode test untuk aturan inti. |
| **Pelajaran** | Untuk proyek tim, prompt terbaik bukan kalimat panjang di chat, tetapi **dokumen spesifikasi permanen** yang memuat aturan *dan* alasannya. |

### 2.2 Code — mekanik utang (bug "uang tidak berkurang")

| | |
|---|---|
| **Initial** | "buatkan yang event utang mengurangi duit, nnti pas di bayar uangnya masuk. Biar lebih punishing" |
| **Iterasi** | "mana kok g berkurang" → "masih g ngurang pak" (AI tidak bisa mereproduksi; di sisinya uang selalu berkurang) |
| **Final** | "1. main di scene TechArt, 2 Bu darto malam 1 3. HUD kanan atas" → lalu "gini aja, aku mainin km liatin bisa ga" (AI mengamati Editor lewat MCP saat pemain memainkan) |
| **Hasil** | Logika sudah benar sejak awal. Yang hilang adalah **umpan balik visual**: `HudFeedback` hanya bereaksi saat uang naik, sehingga penurunan terlihat seperti tidak terjadi. Prompt penutup: "beri aku efek juice yang sama ketika ngutang". |
| **Pelajaran** | Laporan bug ke AI harus berisi **langkah reproduksi** (scene, karakter, malam, lokasi di layar). "Tidak jalan" saja membuat AI menebak. |

### 2.3 Code — kesabaran hanya untuk sebagian pembeli

| | |
|---|---|
| **Initial** | (GDD awal) semua pembeli punya bar kesabaran `PatienceSeconds`. |
| **Final** | "menurutku, sistem waktu sebaiknya di beberapa orang saja, tidak semua. Yang ada adalah: Driver Ojol, Anak SD dan Mahasiswa" |
| **Hasil** | Field baru `CustomerData.HasPatienceTimer` (checkbox di Inspector). Desainer bisa mengatur per pembeli tanpa menyentuh kode. |
| **Pelajaran** | Sebut **nama karakter konkret**, bukan "beberapa pembeli". AI memilih solusi berbasis data karena `AGENTS.md` melarang hardcode. |

### 2.4 Narrative — naskah dialog bercabang

| | |
|---|---|
| **Initial** | "buatkan dialog untuk pembeli-pembeli di game warung madura aku" |
| **Masalah** | Dialog linear tanpa pilihan, bahasa baku ("Selamat malam, saya ingin membeli…"), terlalu panjang untuk kotak dialog, dan **menggurui**: pembeli sendiri bilang "rokok tidak baik untuk anak", padahal inti game adalah keputusan tidak dinilai saat itu juga. |
| **Iterasi 2** | Menempelkan ringkasan GDD + daftar pembeli, lalu: "buat dialog bercabang, tiap pembeli ada pilihan jawabannya" → cabang terlalu banyak (4–5 pilihan, 5 lapis), tidak terhubung ke tombol KTP/HP. |
| **Final** | "Kamu penulis naskah game naratif ala *Papers, Please*. Settingnya warung Madura di kampung, malam hari; pemain penjaga warung. **Aturan:** (1) Tiap pembeli punya dialog **3 lapis**: Lapis 1 pembeli membuka, pemain pilih 1 dari **3** jawaban; Lapis 2 pembeli menjawab, pemain pilih 1 dari **2**; Lapis 3 pembeli menutup, lalu pemain menekan Layani atau Tolak. (2) Pilihan yang memicu pemeriksaan diberi tanda `[cek KTP]` atau `[cek HP]`. (3) **Jangan pernah menilai** benar atau salah; pembeli tidak tahu dirinya ujian. Akibat hanya muncul di cutscene akhir shift. (4) Bahasa Indonesia sehari-hari dengan logat Jawa Timur/Madura ringan ("Cak", "Suwun"), **maksimal 20 kata per kalimat**. (5) Tulis juga reaksi saat Layani dan saat Tolak. (6) Buat dulu **tabel jadwal kedatangan** 3 malam (8, 9, 10 pembeli) beserta flag snake_case yang menentukan siapa kembali di malam 2–3, baru dialognya. Pembeli: Pak RT (tutorial), driver ojol, ibu rumah tangga yang mau ngutang beras, anak SD beli rokok "buat bapak", bapak pekerja yang top-up judi online, remaja SMA, mahasiswa top-up game." |
| **Prompt lanjutan** | "Untuk kunjungan kembali cukup 1–2 lapis. Isinya harus berubah sesuai flag dari malam sebelumnya, dan Pak RT jadi pembawa kabar akibatnya." · "Tulis caption cutscene akibat, satu kalimat, tanpa kata 'salah' atau 'dosa'." |
| **Hasil** | `Dialogue.md`: 7 pembeli utama + juragan, 3 malam, flag lintas malam (`rokok_anak_sd`, `topup_judol`, `ibu_dihutangi`, `ojol_ditolak`, dst.), lalu diisi ke `CUS_*.asset` lewat Inspector. |
| **Kurasi manual** | Menerima usulan AI agar Ibu rumah tangga menjadi **istri Bapak pekerja**, supaya dua cerita saling terkait dan artist cukup menggambar satu karakter. Mengganti nama (Pak Darto → Pak Hartono, Bu Darto → Bu Clarisa). Memotong kalimat yang tidak muat di kotak dialog dan menghapus logat yang terasa dibuat-buat. |

### 2.5 Visual — AI sebagai referensi, artist yang men-tracing

Alur: **prompt → pilih referensi terbaik → tracing manual di Aseprite** (kanvas kecil, palet terbatas, outline 1 px) → pecah layer body/head/outfit/ekspresi → import ke Unity. Gambar AI tidak pernah masuk ke game secara langsung.

| Aset | Initial prompt | Masalah | Final refined prompt |
|---|---|---|---|
| Background warung | "warung madura pixel art" | Tampak dari luar jalan, teks di papan rusak, perspektif miring | "Game background reference, 16:9, first-person view from **behind the glass counter** of a small Indonesian *warung Madura* kiosk at night, looking out through the open shop front. Foreground: glass display counter with trays of cigarette packs, rice, eggs, green and blue bottled drinks. Side walls: grey corrugated roller shutters, colorful sachet strips hanging on the left. **Keep the center opening empty and plain** for a separate street layer. Flat colors, simple shapes, no text, no people." |
| Pembeli (8 karakter) | "indonesian mom character pixel art" | Seluruh badan, ukuran dan gaya tiap karakter berbeda, pixel "palsu" (blur) | "Character bust reference for a pixel art game, **front-facing, shoulders up, centered, plain white background**. Chibi proportions: large head, small simple eyes, tiny mouth, thick dark outline, flat shading with one shadow tone. *[karakter]*. **Same framing, head size and position for every character in the set.** No text." — *[karakter]*: ibu rumah tangga, rambut sanggul ikat pink, celemek pink di atas kaos oranye, wajah lelah · bapak berpeci hitam dan sarung · driver ojol jaket hijau dan helm · anak SD kemeja putih, dasi dan topi merah · remaja seragam SMA · mahasiswa hoodie · pegawai berbaju batik · pekerja proyek kaos kusam dan handuk di leher |
| Ekspresi | "make him angry" | Pose dan baju ikut berubah | "**Same character, same pose, same clothes, only change the facial expression**: (1) neutral, (2) suspicious — narrowed eyes, one eyebrow raised, (3) angry — furrowed brows, frown." |
| Cutscene anak SD | "anak SD merokok di gang sekolah" | **Ditolak** tool (anak di bawah umur + rokok) | "Pixel art cutscene illustration reference, 16:9, **muted desaturated dusk palette**. Narrow back alley beside a brick wall, a school gate in the background with a **blank sign**. An elementary school student in Indonesian uniform (white short-sleeve shirt, red tie, red-and-white cap) squats against the wall, **face shadowed by the cap brim**, head lowered, somber mood. Two metal trash bins, electrical box on the wall." — rokok, asap, dan tulisan "SDN 1 ANGOP" **digambar manual** saat tracing |
| Layar HP judol (UI) | "online gambling app screenshot" | Meniru logo dan merek asli | "Mobile phone screen UI mockup of a **fictional** slot-machine gambling app, flashy gold and red, big 'SPIN' button, fake jackpot banner, **no real brand names or logos**, portrait 9:16." |

**Kurasi:** 3–6 variasi per aset. Referensi dipilih berdasarkan siluet (tiap pembeli harus beda dari jauh), keterbacaan seragam SD/SMP/SMA di 1280×720, dan kecocokan palet malam.

### 2.6 Audio — SFX, ambience, voice (ElevenLabs) dan musik (Suno)

| Aset | Initial prompt | Masalah | Final refined prompt |
|---|---|---|---|
| Ambience dengung lampu | "lamp buzz" | Terdengar seperti efek sci-fi | "Seamless loop, 30 seconds: quiet **50 Hz electrical hum** of an old fluorescent tube lamp in a small shop at night, occasional faint flicker crackle, close mic, no music, no voices." |
| Ambience jangkrik | "crickets night" | Ada suara burung dan angin kencang | "Seamless loop, 30 seconds: **Indonesian village night** ambience, many crickets chirping at medium distance, calm, no birds, no wind, no music." |
| Ambience kipas | "fan sound" | Kipas industri, terlalu keras | "Seamless loop, 30 seconds: **cheap plastic electric fan** on low speed in a small room, steady soft whir with a slight rattle." |
| SFX laci uang | "cash register" | Bunyi "ka-ching" mesin kasir modern | "Small **wooden cash drawer** sliding open, coins rattling inside, short, close-up, dry room." |
| SFX kantong plastik | "plastic bag" | Terlalu panjang (5 detik) | "Thin **plastic shopping bag** picked up and rustled once, **under 1 second**, close-up." |
| SFX KTP | "card sound" | Bunyi kartu remi dikocok | "Plastic **ID card placed down on a glass counter**, single light tap, very short." |
| SFX HP getar | "phone notification" | Nada dering merek tertentu | "Smartphone **vibrating on a glass counter**, two short buzzes, no ringtone." |
| SFX tolak | "error sound" | Terlalu kasar, bikin kaget | "Short **soft** negative UI sound, low two-note descending tone, muted, not harsh, under 0.6 seconds." |
| Voice babble | "Indonesian man says 'kopi satu, Cak'" | Logat dan kata-kata aneh, durasi panjang | "**Gibberish mumbling, no real words**, cartoon game character babble, one short phrase about 1 second, *[suara]*." — *[suara]*: anak laki-laki bernada tinggi · bapak paruh baya suara rendah hangat · ibu lelah · pemuda cepat bersemangat · pegawai kantor sopan · pekerja proyek serak. Hasilnya dipotong menjadi **blip** pendek per suku kata. |
| Musik radio | "dangdut koplo song" | Ada vokal dan lirik, terlalu ramai untuk latar | "**Instrumental** dangdut koplo, 128 BPM, kendang koplo groove, suling bamboo flute melody, electric bass, light keyboard, **lo-fi AM radio sound from a small speaker**, slightly muffled, background music, **no vocals**." — dipotong manual menjadi loop 28 detik |
| Jingle akhir malam | "victory jingle" | Terdengar seperti game arcade barat | "Short **4-second** cheerful end-of-level jingle, gamelan-style metallophone with a kendang hit, bright, resolving ending, instrumental." |

**Finishing manual (Audacity):** potong awal/akhir, crossfade agar loop mulus, normalisasi ke −1 dB, konversi mono untuk SFX. Semua audio di atas dipakai di build. Hanya stinger cutscene buruk dan musik 3 ending yang tetap memakai rekaman CC0 dari Freesound.

---

## 3. Troubleshooting saat AI gagal

| Kasus | Gejala | Penyebab | Solusi |
|---|---|---|---|
| Bug "utang tidak mengurangi uang" | Pemain melihat angka tidak berubah; AI tidak bisa mereproduksi | Bukan bug logika; efek visual hanya untuk uang naik | Prompt dengan langkah reproduksi, AI mengamati Editor via MCP, tambah efek "-Rp" |
| Test tidak jalan | AI melaporkan selesai, tetapi test belum diverifikasi | Unity sedang di Play Mode saat AI menjalankan Test Runner | Keluar Play Mode, minta AI menjalankan ulang: "udah keluar play mode, jalankan testnya" |
| (Dicegah) event "bocor" antar Play | Risiko listener terpanggil dua kali setelah Play kedua | Domain reload dimatikan, field `static` di `GameEvents` tidak ter-reset | `ResetAll()` dengan `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`, ditulis sebagai aturan di `AGENTS.md` |
| AI mengubah file milik orang lain | AI mengedit `.asset` data konten untuk balancing | Permintaan menyentuh angka di data | AI diwajibkan menyebutkannya di laporan; programmer meninjau dan mengabari anggota lain |
| Gaya karakter tidak konsisten | Tiap prompt menghasilkan proporsi dan framing berbeda | Model tidak "mengingat" karakter sebelumnya | Template prompt tetap (framing, ukuran kepala, outline) dan hanya bagian *[karakter]* yang diganti; konsistensi akhir dijamin lewat tracing manual |
| Prompt cutscene ditolak | Tool menolak gambar anak merokok | Kebijakan konten soal anak di bawah umur | Prompt hanya meminta suasana dan pose; rokok dan asap ditambahkan manual oleh artist |
| Teks di gambar rusak | Papan nama dan label di gambar jadi huruf acak | Image AI lemah di teks | Minta "blank sign / no text", tulis teks manual |
| Loop audio terdengar "patah" | Ada klik di titik ulang ambience/musik | Hasil generasi tidak benar-benar seamless | Crossfade dan potong di zero-crossing di Audacity |
| Dialog menggurui | NPC memberi tahu pemain mana yang benar | LLM cenderung menambahkan pesan moral | Aturan eksplisit di prompt: "jangan pernah menilai; pembeli tidak tahu dirinya ujian" |
| Flag tidak konsisten | Pembeli malam 3 merujuk kejadian yang tidak pernah terjadi | Dialog ditulis per karakter, terpisah dari jadwal | Minta **tabel jadwal + flag dulu**, baru dialog; tabel jadi acuan programmer |

---

## 4. Refleksi

**Yang berhasil**
- Spesifikasi tertulis (`AGENTS.md`) membuat AI konsisten lintas sesi. Satu programmer bisa menyelesaikan seluruh logika game dalam kurang dari sehari.
- Logika dipisah dari MonoBehaviour, sehingga aturan bisa dites tanpa membuka scene. Test menjadi "jaring pengaman" untuk kode buatan AI.
- MCP for Unity memungkinkan AI membaca Console dan scene langsung, tidak hanya menebak dari kode.

**Limitasi AI**
- AI tidak bisa melihat apa yang dilihat pemain. Bug persepsi (efek yang tidak ada) baru ketemu setelah pemain memainkan langsung.
- AI kadang melaporkan "selesai" sebelum diverifikasi. Kami selalu menuntut bukti: test hijau, Console bersih, Play dari Menu sampai Ending.
- Image AI tidak bisa menghasilkan pixel art yang bersih dan konsisten antar karakter. Karena itu hasilnya hanya kami pakai sebagai **referensi komposisi dan warna**; semua sprite dan UI di game di-tracing ulang oleh artist.
- Audio AI cepat untuk SFX pendek, tetapi loop panjang dan suara bicara masih perlu banyak finishing manual.
- LLM paham struktur cerita bercabang, tetapi logat Madura-nya dangkal dan kadang stereotip. Kalimat akhir tetap kami sunting sendiri.

**Etika dan hak cipta**
- Audio dibuat dengan ElevenLabs dan Suno sesuai ketentuan lisensi masing-masing (`[ISI: paket akun]`). Audio pihak ketiga lain berlisensi **CC0** (Freesound); font **Bree Serif** berlisensi SIL OFL 1.1. Daftar lengkap ada di `Assets/Audio/CREDITS.md`.
- Gambar AI hanya menjadi referensi; karya final adalah hasil tracing artist. Prompt sengaja tidak menyebut nama seniman atau game lain, dan aset bermerek (logo aplikasi judi, merek rokok) diganti dengan versi fiktif. Kami mencantumkan penggunaan AI secara terbuka di halaman itch.io dan di video.
- Tema sensitif (rokok untuk anak, judi online) ditampilkan sebagai **akibat**, bukan glorifikasi. Game tidak memberi skor moral; pemain menilai sendiri.
- Kode buatan AI tetap ditinjau manusia dan dites sebelum di-merge ke `main`.

**Kesimpulan alur kerja**
AI paling berguna sebagai **pelaksana yang cepat**, dengan manusia sebagai **perancang dan penguji**. Waktu yang dulu habis untuk mengetik kode berpindah ke menulis spesifikasi yang jelas, mengkurasi hasil, dan menguji.
