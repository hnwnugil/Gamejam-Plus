# The Maduras

*Open until the End of Times.* Jaga warung Madura selama tiga malam. Layani atau tolak tiap pembeli; akibatnya baru terlihat setelah warung tutup.

- **Main:** https://nugil.itch.io/the-maduras
- **Video tutorial:** `[ISI link playlist YouTube]`
- **AI Prompt Log Book:** [`Docs/WGAI/PromptLogBook.md`](Docs/WGAI/PromptLogBook.md)

## Membuka proyek

1. Unity **6000.6.0f1** (Unity 6), modul WebGL dan/atau Windows Build Support.
2. Clone repo (pakai Git LFS), buka foldernya lewat Unity Hub.
3. Buka `Assets/Scenes/Menu.unity`, tekan Play.

Build: *File → Build Profiles* → Web atau Windows. Urutan scene: `Menu` (0), `Main` (1).

## Struktur

```
Assets/_Scripts/
  Core/       GameEvents, enum, definisi ScriptableObject     (bersama)
  Gameplay/   GameManager (state machine), aturan, dialog     (programmer)
  UI/         binding HUD, kartu KTP/HP, setoran, ending      (programmer)
  FX/ Audio/  efek, lighting, audio; hanya mendengar event    (tech art)
  Tests/      EditMode test aturan inti
Assets/Data/  isi konten: pembeli, malam, cutscene, GameConfig
```

Arah dependensi: `UI → Gameplay → Core ← FX / Audio`. Detail teknis lengkap ada di [`AGENTS.md`](AGENTS.md).

Test: *Window → General → Test Runner → EditMode → Run All*.

## Penggunaan AI

Kode dikerjakan bersama Claude Code (dengan `AGENTS.md` sebagai spesifikasi), naskah dialog dibantu LLM. Sprite dan UI: referensi digenerate dengan ChatGPT, lalu di-tracing manual oleh artist. Audio: ElevenLabs (SFX, ambience, suara) dan Suno (musik). Rincian prompt dan refleksi ada di Prompt Log Book.

## Kredit

Tim: Hilmi Nugraha Wirasaputra (programmer), M. Farrel Dwi Aditra (musik), Tegar Rachmadi (2D artist). Sebagian kecil audio (stinger dan musik ending) CC0 dari Freesound, font Bree Serif (SIL OFL 1.1). Daftar lengkap: [`Assets/Audio/CREDITS.md`](Assets/Audio/CREDITS.md).
