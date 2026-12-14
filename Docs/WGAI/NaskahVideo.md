# Naskah Serial Video Tutorial — *The Maduras*

Playlist: **"Bikin Game Warung Madura dengan Generative AI"** · 4 episode · ±28 menit

| Ep | Judul | Durasi | Bagian GenAI |
|---|---|---|---|
| 1 | Dari Ide ke GDD: Merancang Game dengan LLM | 6 menit | (b) narasi, (d) spesifikasi |
| 2 | Aset Visual & Audio: AI sebagai Referensi, Tangan sebagai Finishing | 8 menit | (a) visual, (c) audio |
| 3 | Coding dengan Claude Code: Dari Spesifikasi ke Game Jalan | 9 menit | (d) kode, (b) dialog |
| 4 | Playthrough & Refleksi: Apa yang AI Bisa dan Tidak Bisa | 5 menit | semua |

**Slide:** satu deck per episode, `SlideEp1.pdf` sampai `SlideEp4.pdf` (PNG 1920×1080 di `slides/ep1/` dst.). Slide pertama tiap deck = kartu judul sekaligus thumbnail. Pojok kiri atas tiap slide mencantumkan waktu segmennya.

**Format kolom:** *Layar* = yang direkam. *Narasi* = yang diucapkan (boleh diparafrasekan; jangan dibaca kaku).

**Tips rekaman (rubrik 20%)**
- OBS 1920×1080, 60 fps. Zoom font editor/terminal ke ±18 pt agar terbaca di HP.
- Mic dekat mulut, rekam di ruangan sepi; potong jeda >1 detik saat editing.
- Ganti visual tiap 5–10 detik (zoom-in, potongan gameplay, highlight kotak merah).
- Setiap episode dibuka dengan hook 10 detik dan ditutup dengan "di episode berikutnya…".

---

## Episode 1 — Dari Ide ke GDD: Merancang Game dengan LLM (6:00)

| Waktu | Layar | Narasi |
|---|---|---|
| 0:00–0:20 | Cuplikan cutscene anak SD merokok di gang, lalu judul. | "Kamu menjual sebungkus rokok ke anak SD. Game tidak bilang itu salah. Tapi setelah tutup warung… kamu lihat sendiri akibatnya. Ini *The Maduras*, dan di seri ini kami tunjukkan cara membuatnya dengan bantuan Generative AI." |
| 0:20–1:00 | Wajah/nama anggota tim + peran | "Kami tim tiga orang: Hilmi sebagai programmer, Farrel di musik dan audio, dan Tegar sebagai 2D artist. Proyek ini awalnya untuk game jam 48 jam dengan tema *Roots & Legends* dan *Small Actions, Big Impact*." |
| 1:00–2:00 | Foto warung Madura asli (milik sendiri/CC), lalu sketsa konsep. | "Warung Madura itu ikon: buka 24 jam, 'sampai kiamat'. Idenya: pemain jadi penjaga malam. Tiap pembeli datang, kamu boleh cek KTP atau layar HP-nya, lalu pilih Layani atau Tolak. Mirip *Papers, Please*, tapi akibatnya tidak dinilai saat itu juga. Satu-satunya angka di layar adalah uang." |
| 2:00–3:30 | Layar chat LLM: prompt awal → jawaban → prompt revisi. | "Kami pakai LLM untuk menyusun GDD. Prompt pertama kami terlalu umum: *'buatkan GDD game tentang warung madura'*. Hasilnya generik: ada sistem level, toko upgrade, dan meter moral, persis yang tidak kami mau. Lalu kami beri konteks: tema jam, durasi 48 jam, ukuran tim, dan larangan meter moral. Prompt akhirnya: *'Susun GDD ringkas untuk game jam 48 jam, tema Roots & Legends dan Small Actions Big Impact, tim kecil, Unity 2D, target WebGL. Pemain menjaga warung Madura 3 malam, gameplay ala Papers, Please: cek KTP atau HP, lalu Layani atau Tolak. Satu-satunya angka di layar adalah uang, tidak ada meter moral; akibat keputusan hanya muncul lewat cutscene di akhir shift. Sertakan alur malam, kondisi kalah, 3 ending, dan urutan fitur yang dipotong jika telat.'* Kuncinya: beri **batasan**, bukan cuma ide." |
| 3:30–4:45 | Scroll `AGENTS.md`, highlight §2 (batas wilayah), §5.1 (GameEvents), §6.1 (tabel state). | "GDD lalu kami turunkan jadi dokumen teknis bernama `AGENTS.md`. File ini dibaca otomatis oleh Claude Code setiap sesi. Isinya siapa memegang folder apa, event apa saja yang dikirim gameplay, dan tabel state machine. Ini yang membuat AI tidak menulis kode sembarangan: ia mengikuti kontrak tim." |
| 4:45–5:30 | Diagram pipeline. | "Ini pipeline AI kami. LLM untuk GDD dan dialog, image AI untuk visual, Claude Code untuk kode. Untuk audio: ElevenLabs untuk SFX, ambience, dan suara pembeli, serta Suno untuk musik radio dangdut koplo." |
| 5:30–6:00 | Moodboard / screenshot gaya visual. | "Gaya visualnya pixel art, palet malam hangat dengan lampu neon. Di episode 2 kita bikin referensinya dengan AI, lalu artist kami men-tracing semuanya secara manual." |

---

## Episode 2 — Aset Visual & Audio: AI sebagai Referensi, Tangan sebagai Finishing (8:00)

> Bagian visual dibawakan Tegar, bagian audio dibawakan Farrel. Prompt lengkap ada di Log Book §2.5–2.6.

| Waktu | Layar | Narasi |
|---|---|---|
| 0:00–0:20 | Split screen: referensi AI di kiri, sprite hasil tracing di kanan. | "Kiri dibuat AI, kanan yang masuk ke game. Kami tidak memakai gambar AI langsung. AI kami pakai sebagai referensi, lalu semuanya di-tracing ulang dengan tangan." |
| 0:20–1:00 | Daftar aset: 8 pembeli × 3 ekspresi, background warung, cutscene, KTP, HP, tombol. | "Kebutuhan kami: delapan pembeli dengan tiga ekspresi, background warung dari balik etalase, ilustrasi cutscene, kartu KTP, layar HP, dan tombol UI. Semua harus satu gaya." |
| 1:00–2:30 | ChatGPT: prompt "indonesian mom character pixel art" → hasil berantakan → template prompt final → 4 variasi. | "Prompt pertama terlalu pendek, hasilnya seluruh badan, gaya beda-beda, pixel-nya blur. Solusinya **template prompt**: framing setengah badan, latar putih, ukuran kepala sama, outline tebal. Yang diganti hanya deskripsi karakternya. Untuk ekspresi, kami tegaskan: *same character, same pose, only change the facial expression*." |
| 2:30–3:15 | Prompt cutscene anak SD ditolak → prompt suasana → referensi gang sekolah. | "Ini contoh AI gagal: prompt anak SD merokok ditolak tool. Jadi kami minta suasana dan posenya saja: gang, gerbang sekolah, wajah tertutup topi. Rokok, asap, dan tulisan papan sekolah kami gambar sendiri. AI juga selalu merusak teks, jadi semua tulisan dibuat manual." |
| 3:15–4:45 | **Time-lapse tracing di Aseprite**: referensi di layer bawah (opacity 30%), outline 1 px, isi warna dengan palet terbatas, pecah layer body/head/outfit/ekspresi. | "Inilah bagian terpenting. Referensi AI ditaruh di layer bawah, lalu di-tracing piksel per piksel dengan palet yang sama untuk semua karakter. Karakter dipecah jadi body, head, outfit, dan ekspresi dengan pivot sama, supaya di Unity bisa ditumpuk. UI seperti KTP dan layar HP juga diproses dengan cara yang sama." |
| 4:45–6:30 | ElevenLabs: prompt "lamp buzz" (terdengar sci-fi) → prompt final 50 Hz hum. Putar before/after. Lalu SFX laci uang, KTP, dan voice babble. | "Untuk audio, kuncinya **deskripsi fisik**: bukan 'lamp buzz', tapi 'dengung 50 Hz lampu neon tua di toko kecil, ada kretek kecil sesekali'. Untuk suara pembeli, kami tidak minta kalimat bahasa Indonesia karena logatnya aneh. Kami minta *gibberish mumbling*, lalu dipotong jadi blip per suku kata." |
| 6:30–7:15 | Suno: "dangdut koplo song" (ada vokal) → prompt instrumental lo-fi radio. Audacity: crossfade loop. | "Musik radio dari Suno. Versi pertama ada vokal dan terlalu ramai. Prompt final: instrumental, kendang koplo, suling, suara radio AM yang sember. Lalu di Audacity kami potong jadi loop 28 detik dengan crossfade supaya tidak ada klik." |
| 7:15–8:00 | Unity: import sprite (Filter Point, Compression None), Sprite Atlas; hasil di game dengan lighting dan audio. | "Di Unity: Filter Mode *Point* supaya tidak blur, dikemas ke Sprite Atlas untuk WebGL. Ini hasilnya, lengkap dengan lighting malam dan suasananya. Episode berikutnya: menghidupkan semuanya dengan kode." |

---

## Episode 3 — Coding dengan Claude Code: Dari Spesifikasi ke Game Jalan (9:00)

| Waktu | Layar | Narasi |
|---|---|---|
| 0:00–0:20 | Time-lapse terminal Claude Code menulis kode + game jalan. | "Seluruh logika game ini ditulis bersama AI dalam kurang dari sehari. Tapi bukan dengan bilang 'buatkan game'. Ini caranya." |
| 0:20–1:30 | Diagram assembly. | "Arsitekturnya satu arah. Gameplay hanya *mengirim* event, misalnya `CustomerArrived` atau `DecisionMade`. Efek, audio, dan UI hanya *mendengar*. Jadi empat orang bisa kerja paralel tanpa saling rusak, dan AI tidak bisa 'curang' memanggil efek dari gameplay karena assembly-nya memang tidak saling kenal." |
| 1:30–3:00 | Terminal: Claude Code membaca `AGENTS.md`, membuat `GameEvents.cs`, `GameManager.cs`. Highlight tabel state. | "Claude Code membaca `AGENTS.md` lalu membuat `GameManager` sebagai state machine: NightStart, Customer, ShiftEnd, Deposit, Cutscenes, Ending. Aturan seperti antrean pembeli, kesabaran, dan ending ditulis sebagai kelas C# biasa, bukan MonoBehaviour." |
| 3:00–3:45 | Test Runner: 8 test hijau. | "Kenapa dipisah? Supaya bisa dites tanpa scene. Delapan EditMode test ini memeriksa aturan inti: flag, uang, ending, kesabaran. Setiap kali AI mengubah kode, test ini yang membuktikan aturan tidak rusak." |
| 3:45–5:00 | Inspector `CUS_AnakSD_M1.asset`: dropdown flag, RequiredFlags. Lalu `Dialogue.md`. | "Konten bukan di kode. Penulis mengisi pembeli lewat Inspector: harga, umur di KTP, seragam, flag. Dropdown flag ini juga buatan AI, supaya tidak ada salah ketik. Naskah dialog 3 lapis kami susun dengan Claude. Kuncinya ada di aturan prompt: tiga lapis pilihan, tanda cek KTP dan cek HP, maksimal 20 kata per kalimat, dan yang paling penting: **pembeli tidak boleh menilai pemain**. Tanpa aturan itu, AI selalu menyelipkan pesan moral. Lalu kami sunting supaya logatnya terasa Madura." |
| 5:00–7:15 | **Studi kasus bug utang.** Rekam ulang chat: prompt awal → "masih g ngurang" → prompt dengan langkah reproduksi → AI mengamati lewat MCP → efek "-Rp" ditambahkan. | "Bagian paling penting: saat AI gagal. Kami minta 'utang mengurangi uang'. AI bilang beres. Kami main, uang terasa tidak berkurang. Dua kali bolak-balik, AI tetap tidak bisa mereproduksi. Yang akhirnya berhasil: memberi langkah reproduksi yang jelas, yaitu scene TechArt, Bu Darto malam 1, HUD kanan atas, lalu membiarkan AI mengamati Editor lewat MCP saat kami bermain. Ternyata logikanya benar; yang tidak ada adalah **efek visual** saat uang turun. Pelajaran: laporan bug ke AI harus sejelas laporan bug ke manusia." |
| 7:15–8:30 | Prompt "sistem waktu di beberapa orang saja…" → checkbox `HasPatienceTimer` di Inspector. | "Contoh prompt yang baik: sebut nama konkret. 'Timer hanya untuk Driver Ojol, Anak SD, dan Mahasiswa.' Hasilnya bukan if-else nama karakter, tapi checkbox di data. Jadi desainer bisa mengubahnya sendiri." |
| 8:30–9:00 | Build Settings → WebGL → itch.io. | "Terakhir, build WebGL dan upload ke itch.io. Episode terakhir: kita mainkan, lalu jujur soal batas-batas AI." |

---

## Episode 4 — Playthrough & Refleksi (5:00)

| Waktu | Layar | Narasi |
|---|---|---|
| 0:00–2:30 | Playthrough malam 1 tanpa potong (dipercepat 1.5× di bagian tunggu): Pak RT, Ojol, Anak SD minta rokok, cek KTP, Bapak top-up, setoran, cutscene. | (Komentar ringan saat bermain) "Anak SD minta rokok 'buat bapak'… seragamnya kelihatan. Kalau dilayani, uang naik… tapi lihat nanti setelah tutup." |
| 2:30–3:00 | Montase tiga ending: Warung Berkah, Laris tapi Rusak, Dipecat Juragan. | "Ada tiga ending, tergantung berapa akibat buruk yang kamu timbulkan, dan apakah setoranmu cukup." |
| 3:00–4:15 | Slide refleksi. | "Refleksi kami. AI sangat cepat sebagai pelaksana, tapi tidak bisa melihat apa yang pemain lihat. AI juga sering bilang 'selesai' sebelum terbukti, jadi kami selalu minta bukti: test hijau dan game dimainkan. Untuk visual, AI belum bisa menghasilkan pixel art yang konsisten, jadi tetap butuh artist untuk tracing. Soal etika: gambar AI hanya jadi referensi, merek dan logo diganti versi fiktif, dan penggunaan AI kami cantumkan terbuka. Tema rokok anak dan judi online kami tampilkan sebagai akibat, bukan untuk dirayakan." |
| 4:15–5:00 | Kartu penutup dengan link. | "Game bisa dimainkan gratis di itch.io, source code ada di GitHub, dan semua prompt kami ada di Prompt Log Book. Kesimpulannya: AI memindahkan kerja kita dari *mengetik* ke *merancang dan menguji*. Terima kasih sudah menonton." |
