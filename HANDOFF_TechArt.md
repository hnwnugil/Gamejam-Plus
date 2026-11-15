# Serah-terima Tech Art & Musik → Programmer

Semua efek dan audio hanya **mendengarkan `GameEvents`** (dan membaca `ICustomerReader`); tidak ada yang mengubah
state gameplay. Kode Programmer (`GameManager`, `CustomerView`, `KtpCard`, `HUD`, `EndingScreen`, dst.) **tidak diubah**.

## 0. Status singkat

- Semua polish sudah terpasang dan dites di **`Scenes/_Sandbox_TechArt.unity`**. Sandbox ini berisi salinan
  `GameManager`, `Customer`, `HUDCanvas`, `CutsceneCanvas` dari `Main` (grup `--- GAMEPLAY`), jadi bisa dimainkan
  penuh dari malam 1 sampai ending.
- **`Main.unity` belum memakai hasil polish** (masih versi lama tanpa audio, lighting, HUD baru).
- Build settings: **`Menu` → `Main`**. Build WebGL percobaan (Menu → sandbox): 12.7 MB, 60 fps di browser, tanpa error.

**Untuk build final ada dua pilihan:**
1. **Pindahkan isi sandbox ke `Main`** (bagian 2 di bawah), atau
2. **Pakai sandbox sebagai scene game**: ubah `MainMenu._sceneName` di `Menu.unity` ke `_Sandbox_TechArt`,
   aktifkan sandbox di build settings, dan matikan objek `--- TEST`.

## 1. Alur scene

| Scene | Isi |
|---|---|
| `Menu.unity` | Latar warung redup, judul, tombol **Mulai** (`MainMenu` → `Main`) dan **Keluar** (`MenuQuit`, otomatis disembunyikan di WebGL). Klik Mulai juga membuka izin audio browser. |
| `Main.unity` | Game (versi Programmer). `EndingScreen._sceneName` = `Main` (main ulang). |
| `_Sandbox_TechArt.unity` | Game + semua polish. `EndingScreen._sceneName` = `Menu`. |

## 2. Yang perlu dipindahkan ke `Main` (pilihan 1)

| Bagian | Cara |
|---|---|
| Audio | Taruh prefab **`Prefabs/Audio/AUD_AudioRig`** di root scene (AudioManager+GameplaySfx, Ambience, CutsceneAudio, Music, Voice; semua referensi sudah tersambung). |
| Fade & shake | Prefab **`Prefabs/FX/FX_ScreenFade`** (Overlay, Sort Order 100, scene dibuka hitam) dan **`FX_CameraShake`** (target kosong = `Camera.main`). |
| Kamera & lighting 2D | Kamera: ortho **3.6**, latar `#0B0D14` **alpha 255**, **Renderer index 1** (`Settings/Renderer2D_Warung`). Salin grup `--- LIGHTING` (`Light_Global`, `Light_Neon` + `LightFlicker`, `Light_Etalase`). Semua sprite pakai material **Sprite-Lit-Default**. |
| Latar & etalase | Sprite `warung madura` (layer Background) + **`Mask_Etalase`** (Sprite Mask, y = −2.14). |
| Pembeli | Objek `Customer` di **y = −2.0**, sorting layer **Customer**, keempat SpriteRenderer **Visible Inside Mask**. Tambah **`FX_CustomerMotion`** (isi `_customer`, `_anchor` = Body, frame Shadow8–14 / Shadow1–7). |
| HUD | Salin `HUDCanvas` sandbox (sudah memakai aset `Art/UI/UI UX_`), atau tiru: panel Malam/Rp, bubble `dialog.png`, bar kesabaran, pilihan `Bar jawaban` (9-slice), tombol bergambar, kertas `Laporan malam`, kartu KTP 351×213 dengan anak `Art`. |
| Efek HUD | **`FX_HudFeedback`** (panel uang membal, teks `MoneyFloat` "+Rp X", bar kesabaran berdenyut < 30%; `_reader` = GameManager). |
| KTP bergambar | **`FX_KtpArt`**: gambar KTP UI/UX dicocokkan lewat `KtpName`; teks dinamis kartu disembunyikan bila ada gambar. |
| Cutscene | `CutsceneCanvas/Root/CaptionStrip` (gradien `UI_GradientBawah` di belakang caption). |
| Ending | **`FX_EndingSequence`** (judul → rekap → tombol; tombol `BtnRestart` perlu `CanvasGroup`) + teks `EndingRoot/Stats`. |

**Jangan dibawa ke Main:** `FxTestRaiser`, `CUT_Mock` (khusus sandbox).

## 3. Event → efek/audio

| Event | Yang terjadi |
|---|---|
| `NightStarted` | Fade dari hitam; ambience (jangkrik 0.25, kipas 0.4, dengung 0.025) fade in, sama di semua malam; radio mulai |
| `CustomerArrived` | Siluet berjalan dari kiri/kanan (acak) → menghadap depan → berganti ke pembeli; voice gibberish selama kalimat (pitch = `VoicePitch`); ambience turun 50% selama bicara |
| `CustomerAnswered` | Voice gibberish; ambience turun 50% |
| `CustomerInspected` | KTP: bunyi kartu (diam bila tidak punya KTP), kartu bergambar bila ada. HP: bunyi kartu |
| `DecisionMade` | Layani: kantong plastik (Price 0 → bunyi tolak). Tolak: bunyi tolak + camera shake. Pembeli memudar ke siluet lalu berjalan keluar (ditolak = lebih cepat). Voice berhenti |
| `CustomerLeftImpatient` | Pembeli pergi cepat; voice berhenti |
| `MoneyChanged` | Panel uang membal + "+Rp X" melayang (tanpa bunyi) |
| (Patience < 30%) | Bar kesabaran berdenyut merah |
| `ShiftEnded` | Layar dip singkat; radio fade out; jingle rekap |
| `CutsceneStarted` | Fade dari hitam → tahan → ke hitam sebelum `Duration` habis; snapshot Cutscene (musik −10 dB, ambience −20 dB); stinger 50% (`Stinger` atau cadangan bila `IsBad`) |
| `CutsceneEnded` | Snapshot kembali Default (jeda 0.1 dtk) |
| `GameEnded` | Fade dari hitam; ambience & radio fade out; musik ending; judul → rekap → tombol muncul bertahap |

Mixer `MIX_Main`: grup Voice **+6 dB** di kedua snapshot (klip voice pelan).

## 4. Data yang sudah diubah / perlu diisi

**Sudah diubah (aset bersama, berlaku juga di Main):**
- Nama mengikuti gambar KTP UI/UX: **Pak Darto → Pak Hartono** (Hartono Rian), **Bu Darto → Bu Clarisa** (Clarisa Risa),
  Pak RT = Iyan Suharjo, Ojol = Nugraha Riady, Mahasiswa = Mamat Yunus. Dialog Pak RT dan caption cutscene ikut.
  ID internal (`CUS_PakDarto_*`, `CUS_BuDarto_*`) tidak diganti.
- `CUT_AnakMerokok` dan `CUT_GajiHabis` sudah diberi ilustrasi.

**Belum:**

| `Data/Cutscenes` | Dipicu oleh | Ilustrasi |
|---|---|---|
| `CUT_AnakMerokok` | Layani `CUS_AnakSD_M1` (malam 1) | `Art/Cutscenes/CUT_GerbangSekolah` ✅ |
| `CUT_GajiHabis` | Layani `CUS_PakDarto_M1` (malam 1) | `Art/Cutscenes/CUT_GajiHabis` ✅ |
| `CUT_AnakLayangan` | Tolak `CUS_AnakSD_M1` (malam 1) | belum ada |
| `CUT_GajiUtuh` | Tolak `CUS_PakDarto_M1` (malam 1) | belum ada |
| `CUT_IbuMenangis` | Tolak `CUS_BuDarto_M1` (malam 1) | belum ada |
| `CUT_GagalTurnamen` | Tolak `CUS_Mahasiswa_M2` (malam 2) | belum ada |
| `CUT_AnakMerokokTeman` | Layani `CUS_AnakSD_M3` (malam 3) | belum ada |

Ilustrasi baru: **2064×1152**, nama `CUT_NamaCutscene.png`, di `Art/Cutscenes` (Sprite, Bilinear, Max Size 4096).

- **KTP Remaja** (`CUS_Remaja_M2`, 16 th) belum diubah: gambar KTP Orang4 (Arifin, lahir 2007 = 19 th) bentrok dengan cerita.
- **`Expressions`** pembeli (curiga, marah) masih kosong.

## 5. Keputusan yang perlu diketahui tim

- **Motor lewat** (GDD) ditiadakan dari ambience.
- **Tween zoom/parallax cutscene** dibatalkan: ilustrasi cukup fade in/out.
- **Bunyi laci uang** tidak dipakai saat Layani.
- **2D Renderer** hanya dipakai kamera yang memilih Renderer index 1; renderer default tetap Universal.
  GPU Resident Drawer di `PC_RPAsset` dimatikan (tidak ada MeshRenderer).
- **WebGL:** decompression fallback aktif (Brotli tetap jalan di itch.io), kanvas 1280×720.

## 6. Masih menunggu

- **Musik** (radio dangdut, jingle rekap, 3 musik ending): slot di `AUD_Music` kosong; aman, tidak error.
- **Font** UI/UX (teks game masih LiberationSans).
- **Paket `com.unity.2d.sprite`** ada di `manifest.json` lokal Tech Art, belum di-commit.
