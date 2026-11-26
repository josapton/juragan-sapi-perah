# Juragan Sapi Perah

**Juragan Sapi Perah** adalah game simulasi manajemen peternakan sapi perah yang masih dalam proses pengerjaan. Pemain mengelola alur produksi dairy: memperoleh susu, mengolahnya, lalu memenuhi pesanan. Ke depannya, game direncanakan memiliki sistem ekonomi dan progression untuk mengembangkan peternakan.

> **Status: Dalam pengembangan.** Proyek ini masih berupa prototipe; fitur, konten, dan mekanik dapat berubah. Fitur yang tercantum di bagian rencana belum tentu sudah tersedia di dalam game.

## Konsep permainan

Rencananya, pemain akan:

1. Memerah sapi untuk mendapatkan susu mentah.
2. Mengolah susu melalui proses seperti pasteurisasi atau fermentasi.
3. Membawa produk ke kios penjualan untuk memenuhi pesanan sebelum kedaluwarsa.
4. Menggunakan hasil penjualan untuk membeli sapi dan peralatan serta meningkatkan fasilitas.

Produk yang direncanakan mencakup susu segar, yogurt, dan keju. Visi pengembangan jangka panjang juga mencakup perawatan dan peningkatan level sapi, beragam peralatan, achievement, serta progression dari peternak pemula hingga Raja Dairy.

## Kondisi prototipe

Struktur proyek saat ini sudah memiliki scene dan script awal untuk pemain, stasiun peternakan, objek dairy, pemrosesan, pesanan, dan HUD. Semua itu masih bagian dari pengerjaan prototipe dan belum mewakili game final.

Detail visi, rancangan mekanik, dan tahapan pengembangan tersedia di [game-design-document.md](./game-design-document.md).

## Teknologi

- [Godot Engine](https://godotengine.org/) **4.7.2 .NET**
- **C#** dengan target **.NET 8.0**
- Proyek 3D dengan kontrol bergaya top-down

## Menjalankan proyek

1. Pasang Godot **4.7.2 .NET** dan .NET SDK yang dapat membangun target `net8.0`.
2. Clone atau unduh repositori ini.
3. Buka `project.godot` menggunakan Godot .NET.
4. Jalankan proyek dari editor Godot.

Scene utama yang dikonfigurasi adalah `Scenes/Main/GameScene.tscn`.

## Kontrol prototipe

| Aksi | Tombol |
|---|---|
| Bergerak | `W` `A` `S` `D` atau tombol panah |
| Interaksi | `E` |
| Interaksi alternatif | `F` |

## Struktur proyek

```text
Assets/       Aset seni, audio, dan font
Resources/    Data produk dairy dan resep
Scenes/       Scene permainan, pemain, stasiun, dan UI
Scripts/      Logika pemain, objek, stasiun, manajer, dan UI
project.godot Konfigurasi proyek Godot
```

## Rencana pengembangan

Garis besar tahapan dalam dokumen desain:

- Fondasi kontrol pemain, lingkungan, dan interaksi.
- Alur produksi dairy serta sistem pesanan.
- Sistem ekonomi, toko, upgrade, dan progression.
- Penyempurnaan UI, audio, visual, dan balancing.

Belum semua tahapan tersebut diimplementasikan. Proyek ini dikembangkan secara bertahap, dan kontribusi maupun masukan sangat dihargai.
