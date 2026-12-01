# 🐄 Juragan Sapi Perah

**Juragan Sapi Perah** adalah game simulasi manajemen peternakan sapi perah 3D bergaya *Kitchen Chaos* yang dibangun menggunakan **Godot Engine 4.7.2 .NET (C#)**. Pemain mengelola alur produksi dairy dari memerah sapi, memproses susu, mengemas paket pesanan, menjual di kios, hingga menginvestasikan keuntungan untuk membeli mesin baru dan meng-upgrade peternakan.

> **Status: Playable Prototype (Core Loop & Progression Lengkap).** Semua mekanik inti sudah berjalan dengan model 3D low-poly prosedural dan audio sintetis; aset 3D eksternal, Main Menu terpisah, dan beberapa fitur ekspansi lanjutan masih dalam daftar rencana.

---

## 🎮 Fitur yang Sudah Diimplementasikan

- **Kontrol & Interaksi:** Gerakan 3D top-down (`WASD` / Arrow Keys), animasi jalan, deteksi raycast station dengan highlight visual (`E` untuk interact, `F` untuk ganti mode resep).
- **Kandang Sapi:** Memerah susu mentah dengan model sapi low-poly animasi idle. Dapat di-upgrade dari **Sapi Lokal → Sapi Holstein (+\$10 kualitas) → Sapi Simmental (+\$25 kualitas)**.
- **Mesin Pasteurisasi:** Mengolah *Susu Mentah → Susu Segar* dengan state machine (`Idle → Processing → Done → Burned`), progress bar 3D, label indikator status (`SIAP AMBIL!`, `Hampir Gosong!`), dan upgrade Lv.1–3 (Lv.3 memiliki fitur **Auto-Stop** anti gosong).
- **Mesin Fermentasi:** Mengolah *Susu Mentah → Yogurt / Keju* (tekan `F` untuk mengganti target produk) dengan upgrade kecepatan Lv.1–3.
- **Stasiun Pengemasan (`PaketDairy`):** Menggabungkan **Susu Segar + Yogurt + Keju** menjadi **Paket Deluxe** untuk memenuhi pesanan bernilai tinggi.
- **Sistem Pesanan (`OrderManager`):** Spawn pesanan dinamis (*Susu Segar*, *Yogurt Segar*, *Keju Sapi*, *Paket Deluxe*), timer kedaluwarsa, dan bonus kecepatan (`+25%`).
- **Toko & Progression (`ShopUI`, tombol `B`):**
  - 5 Tahap Peternakan (*Peternak Pemula* → *Peternak Berkembang* → *Peternak Maju* → *Juragan Sapi* → *Raja Dairy*).
  - Beli unit mesin tambahan (**Mesin Pasteurisasi Baru** & **Mesin Fermentasi Baru**).
  - Upgrade **Sepatu Boot Juragan** (kecepatan gerak pemain Lv.1–3).
- **Save/Load Otomatis (`SaveManager`):** Menyimpan uang, total penghasilan, tahap, mesin yang dibeli, dan level upgrade ke `user://savegame.json` (dengan opsi *Reset Progress* di Toko).
- **UI, Pause, & Audio:** HUD uang/tahap/timer/pesanan, toast notifikasi, Menu Pause (`Esc`), layar Game Over (`R` untuk ronde baru), pagar pembatas arena, dan efek suara prosedural (`SoundManager`).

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

Scene utama: `Scenes/Main/GameScene.tscn`.

---

## 🎹 Kontrol

| Aksi | Tombol |
|---|---|
| Bergerak | `W` `A` `S` `D` atau Arrow Keys |
| Interact (Ambil / Taruh / Proses / Jual) | `E` |
| Ganti Mode Resep Fermentasi (Yogurt ↔ Keju) | `F` |
| Buka / Tutup Toko Upgrade | `B` |
| Pause / Jeda Game | `Esc` |
| Mulai Ronde Baru (saat Game Over) | `R` |

---

## 📁 Struktur Proyek

```text
Assets/       Folder aset seni, audio, dan font
Resources/    Godot Resource (.tres) untuk DairyObjectSO & RecipeSO
Scenes/       Scene permainan, player, stations, dairy objects, dan UI
Scripts/      Logika C# (Player, Stations, DairyObjects, Managers, Progression, UI)
project.godot Konfigurasi proyek Godot & input mapping
```

---

## 📋 Rencana Pengembangan Lanjutan (Sesuai GDD)

Fitur dari [game-design-document.md](./game-design-document.md) yang disiapkan untuk iterasi berikutnya:

- [ ] Sistem perawatan sapi (beri makan, bersihkan kandang, mandikan) & leveling per sapi
- [ ] Kulkas / Cold Storage & mesin pemerahan otomatis
- [ ] Produk lanjutan (Mentega, Es Krim) & Main Menu terpisah
- [ ] Sistem Achievement dengan reward
- [ ] Penggantian model placeholder dengan aset 3D `.glb` dan audio `.wav`/`.ogg` khusus
