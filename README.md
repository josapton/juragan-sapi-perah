<p align="center">
  <img src="Assets/Icons/logo.svg" alt="Juragan Sapi Perah Logo" width="520" />
</p>

# Juragan Sapi Perah

**Juragan Sapi Perah** adalah game simulasi manajemen peternakan sapi perah 3D bergaya *Kitchen Chaos* yang dibangun menggunakan **Godot Engine 4.7.2 .NET (C#)**. Pemain mengelola alur produksi dairy dari memerah sapi, memproses susu, mengemas paket pesanan, menjual di kios, hingga menginvestasikan keuntungan untuk membeli mesin baru dan meng-upgrade peternakan.

> **Status: Playable Prototype (Core Loop, Progression, Main Menu, & Aset 3D `.glb` Lengkap).** Semua mekanik inti, sistem toko/upgrade, perawatan sapi, penyimpanan kulkas, achievement, dan model 3D low-poly `.glb` (dibuat dengan Sculta) sudah terpasang; hanya audio `.wav`/`.ogg` khusus yang tersisa jika ingin mengganti efek suara prosedural.

---

## 🎮 Fitur yang Sudah Diimplementasikan

- **Kontrol & Karakter Pemain:** Gerakan 3D top-down (`WASD` / Arrow Keys) dengan karakter `CharacterBody3D` peternak Indonesia (`player.glb` kaos panjang `#GGMU`, rambut mullet, sepatu boots), **animasi prosedural** (ayunan tangan & kaki, pose angkat barang, *breathing idle*, dorongan interaksi, & ayunan mullet), serta deteksi raycast station dengan highlight visual (`E` untuk interact, `F` untuk ganti mode resep).
- **Kandang Sapi:** Memerah susu mentah dengan model sapi low-poly animasi idle. Mendukung **Perawatan Sapi** (`F` untuk membersihkan kandang & menjaga kebersihan), **Leveling Sapi** (naik hingga Cow Lv.5 setiap 5x perah), upgrade breed (**Sapi Lokal → Sapi Holstein (+\$10) → Sapi Simmental (+\$25)**), serta **Mesin Perah Otomatis (`Auto-Perah Lv.4`)**.
- **Mesin Pasteurisasi:** Mengolah *Susu Mentah → Susu Segar* dengan state machine (`Idle → Processing → Done → Burned`), progress bar 3D, label indikator status (`SIAP AMBIL!`, `Hampir Gosong!`), dan upgrade Lv.1–3 (Lv.3 memiliki fitur **Auto-Stop** anti gosong).
- **Mesin Fermentasi:** Mengolah *Susu Mentah → Yogurt / Keju* dan *Susu Segar → Mentega / Es Krim* (tekan `F` untuk mengganti target produk) dengan upgrade kecepatan Lv.1–3.
- **Stasiun Pengemasan (`PaketDairy`):** Menggabungkan **Susu Segar, Yogurt, Keju, Mentega, dan Es Krim** menjadi paket pesanan bernilai tinggi.
- **Sistem Pesanan (`OrderManager`):** Spawn pesanan dinamis (*Susu Segar*, *Yogurt Segar*, *Keju Sapi*, *Mentega Segar*, *Es Krim Susu*, *Paket Deluxe*), timer kedaluwarsa, dan bonus kecepatan (`+25%`).
- **Toko, Achievement, & Progression (`ShopUI`, tombol `B`):**
  - 5 Tahap Peternakan (*Peternak Pemula* → *Peternak Berkembang* → *Peternak Maju* → *Juragan Sapi* → *Raja Dairy*).
  - Beli unit mesin tambahan (**Mesin Pasteurisasi Baru**, **Mesin Fermentasi Baru**, dan **Kulkas Cold Storage**).
  - Upgrade **Sepatu Boot Juragan** (kecepatan gerak pemain Lv.1–3).
  - **Sistem Achievement** (`AchievementManager`) dengan bonus uang otomatis dan daftar pencapaian di menu Toko.
- **Save/Load Otomatis (`SaveManager`):** Menyimpan uang, total penghasilan, tahap, mesin yang dibeli, dan level upgrade ke `user://savegame.json` (dengan opsi *Reset Progress* di Toko).
- **UI, UX, Kamera, Pause, & Audio:**
  - Tema terpadu (`Resources/UI/GameTheme.tres` & `FredokaBold.tres`) dengan font **Fredoka Bold** (`Assets/Fonts/`) dan **13 ikon vektor SVG custom** (`Assets/Icons/`) di seluruh menu serta label 3D station.
  - **Main Menu Papan Kayu & Spanduk Kios:** Spanduk papan kayu menggantung yang bergoyang lembut di atas diorama 3D peternakan cerah dengan dock tombol horizontal dan ringkasan save.
  - **Kamera Smooth Follow (`FarmCamera`):** Mengikuti pergerakan pemain secara cepat dan halus (tanpa goyangan/shake), dibatasi dalam area pagar.
  - HUD pill kontras tinggi, **Order Cards** dengan progress bar & peringatan waktu, **badge lingkaran merah** di tombol `Toko [B]` saat ada upgrade terjangkau, animasi **Tween** pop-in/out & *punch* uang, toast notifikasi, Menu Pause (`Esc`), layar Game Over (`R`), serta navigasi keyboard/gamepad dengan *modal focus trap*.
  - Pagar pembatas arena dan efek suara prosedural (`SoundManager`).

---

## 🛠️ Teknologi

- [Godot Engine](https://godotengine.org/) **4.7.2 .NET (Mono)**
- **C#** dengan target **.NET 8.0**
- **Jolt Physics** & **GL Compatibility** renderer

---

## 🚀 Cara Menjalankan

1. Pasang **Godot 4.7.2 .NET** dan **.NET SDK** (`.NET 8.0+`).
2. Clone atau unduh repositori ini.
3. Buka `project.godot` menggunakan **Godot .NET**.
4. Klik **Build (`Ctrl+Shift+B`)** lalu tekan **Play (`F5`)**.

Scene utama: `Scenes/Main/MainMenu.tscn`.

---

## 🎹 Kontrol

| Aksi | Tombol |
|---|---|
| Bergerak | `W` `A` `S` `D` atau Arrow Keys |
| Interact (Ambil / Taruh / Proses / Jual) | `E` |
| Rawat Sapi (di Kandang) / Ganti Mode Fermentasi | `F` |
| Buka / Tutup Toko Upgrade | `B` |
| Pause / Jeda Game | `Esc` |
| Mulai Ronde Baru (saat Game Over) | `R` |

---

## 📁 Struktur Proyek

```text
Assets/       Model 3D (.glb), ikon SVG, font, audio, dan tekstur
Resources/    Godot Resource (.tres) untuk DairyObjectSO, RecipeSO, & tema UI (GameTheme.tres)
Scenes/       Scene permainan, Main Menu, player, stations, dairy objects, dan UI
Scripts/      Logika C# (Player, Stations, DairyObjects, Managers, Progression, UI)
project.godot Konfigurasi proyek Godot & input mapping
```

---

## 📋 Rencana Pengembangan Lanjutan (Sesuai GDD)

Fitur dari [game-design-document.md](./game-design-document.md) yang disiapkan untuk iterasi berikutnya:

- [x] Sistem perawatan sapi (bersihkan kandang) & leveling per sapi
- [x] Produk lanjutan (Mentega & Es Krim)
- [x] Sistem Achievement dengan reward
- [x] Kulkas / Cold Storage (simpan produk sementara, dapat dibeli & di-upgrade di Toko)
- [x] Main Menu terpisah (`Scenes/Main/MainMenu.tscn`)
- [x] Mesin pemerahan otomatis (`Auto-Perah Lv.4` di Kandang Sapi)
- [x] Penggantian model placeholder dengan aset 3D `.glb` (dibuat via Sculta)
- [ ] Penggantian audio sintetis dengan file audio `.wav`/`.ogg` khusus (opsional)
