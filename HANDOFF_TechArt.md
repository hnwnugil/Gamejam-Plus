# Serah-terima Tech Art & Musik → Programmer

Semua efek dan audio hanya **mendengarkan `GameEvents`**; tidak ada yang mengubah state gameplay.
Cukup taruh prefab di `Main.unity`, tidak perlu memanggil apa pun dari kode.

## 1. Prefab yang dipasang di `Main.unity`

| Prefab | Isi | Catatan pemasangan |
|---|---|---|
| `Prefabs/Audio/AUD_AudioRig` | AudioManager + GameplaySfx, AmbienceSwitcher, CutsceneAudio, MusicPlayer, VoiceBabble | Taruh di root scene. Referensi antarkomponen dan mixer `MIX_Main` sudah tersambung. |
| `Prefabs/FX/FX_ScreenFade` | Canvas Overlay, Sort Order **100**, layar hitam | Scene dibuka **hitam**, lalu terang saat `NightStarted`. Jangan pasang canvas lain di atas 100. |
| `Prefabs/FX/FX_CameraShake` | Shake ±0.2 dtk saat Tolak | Target kosong = `Camera.main`; pastikan Main Camera ber-tag MainCamera. |

**Jangan dibawa ke Main:** `FxTestRaiser` dan `CUT_Mock` (khusus sandbox Tech Art).

## 2. Event → efek/audio

| Event | Yang terjadi |
|---|---|
| `NightStarted` | Fade dari hitam; ambience (jangkrik, kipas, dengung lampu) fade in; radio mulai (malam 3 ambience 80%) |
| `CustomerArrived` / `CustomerAnswered` | Suara gibberish selama kalimat, pitch = `VoicePitch`; ambience turun ke 50% selama bicara |
| `CustomerInspected` | KTP: bunyi kartu (diam bila `HasKTP` false). HP: bunyi kartu |
| `DecisionMade` | Layani: kantong plastik (Price 0 → bunyi tolak). Tolak: bunyi tolak + camera shake. Voice berhenti |
| `ShiftEnded` | Layar dip singkat; radio fade out; jingle rekap |
| `CutsceneStarted` | Fade dari hitam → tahan → ke hitam sebelum `Duration` habis; snapshot Cutscene (musik −10 dB, ambience −20 dB); stinger (`Stinger` atau cadangan bila `IsBad`) |
| `CutsceneEnded` | Snapshot kembali Default (jeda 0.1 dtk agar cutscene berurutan tidak naik-turun) |
| `GameEnded` | Fade dari hitam; ambience & radio fade out; musik ending sesuai `EndingId` |

## 3. Data yang perlu diisi (Programmer / UI-UX)

**Cutscene = satu ilustrasi penuh + fade.** Isi `Background`, biarkan `Character` kosong.

| `Data/Cutscenes` | Dipicu oleh | Ilustrasi |
|---|---|---|
| `CUT_AnakMerokok` | Layani `CUS_AnakSD_M1` (malam 1) | `Art/Cutscenes/CUT_GerbangSekolah` ✅ |
| `CUT_GajiHabis` | Layani `CUS_PakDarto_M1` (malam 1) | `Art/Cutscenes/CUT_GajiHabis` ✅ |
| `CUT_AnakLayangan` | Tolak `CUS_AnakSD_M1` (malam 1) | belum ada |
| `CUT_GajiUtuh` | Tolak `CUS_PakDarto_M1` (malam 1) | belum ada |
| `CUT_IbuMenangis` | Tolak `CUS_BuDarto_M1` (malam 1) | belum ada |
| `CUT_GagalTurnamen` | Tolak `CUS_Mahasiswa_M2` (malam 2) | belum ada |
| `CUT_AnakMerokokTeman` | Layani `CUS_AnakSD_M3` (malam 3) | belum ada |

Ilustrasi baru dari artist: **2064×1152** (4× dari 516×288), nama `CUT_NamaCutscene.png`, taruh di `Art/Cutscenes`.

**`VoicePitch`** di setiap `CustomerData` masih 1. Saran: anak 1.3, ibu 1.1, bapak 0.85.

## 4. Keputusan yang perlu diketahui tim

- **Motor lewat** (GDD) sengaja ditiadakan dari ambience.
- **Tween zoom/parallax cutscene** (AGENTSTA §6.3) dibatalkan: ilustrasi pixel art cukup fade in/out.
- **Bunyi laci uang** tidak dipakai lagi saat Layani; cocok sebagai `Stinger` cutscene baik bertema uang.

## 5. Masih menunggu

- **Musik** (radio dangdut, jingle rekap, 3 musik ending): slot di `AUD_Music` masih kosong; aman, tidak error.
- **Lighting 2D + `LightFlicker`, Pixel Perfect Camera:** butuh 2D Renderer; perlu persetujuan Programmer.
- **Paket `com.unity.2d.sprite`** sudah ada di `manifest.json` lokal Tech Art, belum di-commit; menunggu persetujuan.
