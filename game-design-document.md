# 🐄 Juragan Sapi Perah — Game Design Document

## Jawaban Singkat: **Ya, 100% Bisa di Godot!**

Godot 4.7.2 .NET (Mono/C#) memiliki semua fitur yang diperlukan untuk mereplikasi dan **melampaui** mekanik Kitchen Chaos:
- **3D Rendering** → Godot 4 dengan Vulkan renderer
- **Physics & Collision** → CharacterBody3D, Area3D, RigidBody3D
- **C# Scripting** → Godot .NET edition, mirip Unity C# tapi lebih ringan
- **UI System** → Control nodes (mirip Unity Canvas)
- **Signals** → Mirip C# Events/Delegates di Unity (bahkan support `+=` syntax)
- **Resources** → Pengganti ScriptableObjects di Unity

> [!TIP]
> **Setup Kamu Sudah Siap!**
> - ✅ .NET SDK 10.0 terinstall
> - ✅ Godot 4.7.2 Mono (C#) ada di `Downloads\Godot_v4.7.2-stable_mono_win64\`
> - ⚠️ Disarankan pindahkan Godot ke folder permanen (misalnya `C:\Godot\`)

---

## 🎮 Konsep Game

**Juragan Sapi Perah** bukan hanya reskin Kitchen Chaos — tapi **upgrade** dengan sistem **Progression & Upgrade** yang bikin pemain ketagihan!

### Core Theme Mapping

| Kitchen Chaos (Asli) | Juragan Sapi Perah (Adaptasi) |
|---|---|
| Dapur restoran | Peternakan sapi perah |
| Memasak pesanan makanan | Memproses & memenuhi pesanan susu/dairy |
| Tomato, Cheese, Bread, dll | Susu segar, Keju, Yogurt, Mentega, Es Krim |
| Memotong bahan | Memerah susu |
| Memasak di kompor | Memproses susu (pasteurisasi, fermentasi) |
| Menyusun piring | Mengemas produk dairy |
| Delivery counter | Truk pengiriman / Kios penjualan |
| Kitchen counters | Meja kerja peternakan |
| Trash can | Tempat limbah / Kompos |
| ❌ Tidak ada progression | ✅ **Sistem Uang, Beli & Upgrade!** |

---

## 💰 FITUR BARU: Sistem Progression & Upgrade

> [!IMPORTANT]
> Ini yang membedakan Juragan Sapi Perah dari Kitchen Chaos! Game dimulai serba manual dan sederhana. Uang yang didapat dari penjualan dipakai untuk membeli peralatan baru dan upgrade yang sudah ada.

### Alur Progression

```mermaid
flowchart LR
    A["🏚️ Awal Game\nSerba Manual"] --> B["💰 Jual Produk\nDapat Uang"]
    B --> C["🛒 Beli Peralatan\nBaru"]
    B --> D["⬆️ Upgrade\nPeralatan"]
    C --> E["📈 Produksi Lebih\nBanyak & Cepat"]
    D --> E
    E --> F["💎 Pesanan Lebih\nMahal & Kompleks"]
    F --> B
```

### 📊 Tahapan Peternakan

| Tahap | Nama | Kondisi | Unlock |
|---|---|---|---|
| 1 | **Peternak Pemula** | 1 sapi, semua manual | Awal game |
| 2 | **Peternak Berkembang** | 2-3 sapi, alat dasar | \$500 total earnings |
| 3 | **Peternak Maju** | 4-5 sapi, mesin semi-otomatis | \$2,000 total earnings |
| 4 | **Juragan Sapi** | 6+ sapi, mesin otomatis | \$5,000 total earnings |
| 5 | **Raja Dairy** | Full automation, premium products | \$15,000 total earnings |

### 🛒 Sistem Toko & Pembelian

#### Sapi (Beli di Pasar Ternak)
| Breed | Harga | Produksi Susu | Kecepatan | Unlock |
|---|---|---|---|---|
| Sapi Lokal | Gratis (starter) | ⭐ | Lambat | Tahap 1 |
| Sapi FH (Friesian Holstein) | \$300 | ⭐⭐⭐ | Normal | Tahap 2 |
| Sapi Jersey | \$500 | ⭐⭐ | Normal | Tahap 2 |
| Sapi Swiss Brown | \$800 | ⭐⭐⭐⭐ | Cepat | Tahap 3 |
| Sapi Simmental Premium | \$1,500 | ⭐⭐⭐⭐⭐ | Sangat Cepat | Tahap 4 |

#### Peralatan (Beli di Toko Peralatan)
| Peralatan | Harga | Efek | Tahap Awal |
|---|---|---|---|
| 🪣 Ember Perah (manual) | Gratis | Perah manual, lambat | 1 |
| 🏭 Mesin Perah Portable | \$400 | 2x kecepatan pemerahan | 2 |
| 🏭 Mesin Perah Otomatis | \$1,200 | Perah otomatis (tinggal ambil) | 3 |
| 🔥 Kompor Pasteurisasi | \$200 | Pasteurisasi manual | 1 |
| 🏭 Mesin Pasteurisasi | \$800 | 3x kecepatan, kapasitas 2 | 3 |
| 🏭 Pasteurisasi Industri | \$2,000 | Auto-pasteurisasi, kapasitas 4 | 4 |
| 🫙 Alat Fermentasi Tradisional | \$150 | Fermentasi lambat | 1 |
| 🏭 Mesin Fermentasi | \$600 | 2x kecepatan | 2 |
| 🏭 Fermentasi Industri | \$1,500 | Auto, pilih produk | 4 |
| 📦 Pengemasan Manual | Gratis | Kemas 1 per 1 | 1 |
| 📦 Mesin Kemas | \$500 | 3x kecepatan | 3 |
| 📦 Auto-Packer | \$1,800 | Otomatis kemas | 4 |
| 🧊 Kulkas Kecil | \$300 | Simpan 5 produk | 2 |
| 🧊 Cold Storage | \$1,000 | Simpan 20 produk | 3 |
| 🚛 Truk Kecil | \$700 | Kirim 3 pesanan sekaligus | 2 |
| 🚛 Truk Besar | \$2,500 | Kirim 8 pesanan + bonus jarak | 4 |

### ⬆️ Sistem Upgrade (Per Station)

Setiap station yang sudah dibeli bisa di-upgrade sampai **Level 3**:

```mermaid
flowchart LR
    L1["Level 1\nBase Speed\nBase Capacity"] -->|"💰 Upgrade Cost"| L2["Level 2\n+50% Speed\n+1 Capacity"]
    L2 -->|"💰💰 Upgrade Cost"| L3["Level 3\n+100% Speed\n+2 Capacity\nAuto-Warning"]
```

**Contoh Upgrade Mesin Pasteurisasi:**
| Level | Speed | Kapasitas | Fitur Tambahan | Biaya Upgrade |
|---|---|---|---|---|
| Lv.1 | 1x | 1 slot | - | (harga beli) |
| Lv.2 | 1.5x | 2 slot | Warning sebelum gosong | \$400 |
| Lv.3 | 2x | 3 slot | Auto-stop (tidak bisa gosong) | \$900 |

### 🐄 Sistem Sapi

Sapi bukan hanya sumber susu, tapi juga perlu **dirawat**:

| Aksi | Efek | Konsekuensi Jika Diabaikan |
|---|---|---|
| Memberi makan | Sapi bisa diperah | Sapi tidak produksi susu |
| Membersihkan kandang | +20% kualitas susu | Kualitas susu turun, harga jual turun |
| Memandikan sapi | +10% mood bonus | Produksi melambat |

**Sapi juga punya level:**
- Semakin sering diperah → sapi naik level → produksi meningkat
- Level max: 5 per sapi

### 📈 Sistem Pesanan yang Berkembang

| Tahap Game | Jenis Pesanan | Harga Jual | Timer |
|---|---|---|---|
| 1 - Pemula | Susu Segar saja | \$10-20 | Santai (90s) |
| 2 - Berkembang | Susu + Yogurt | \$20-50 | Normal (75s) |
| 3 - Maju | Susu + Yogurt + Keju | \$50-100 | Ketat (60s) |
| 4 - Juragan | Paket Combo, Premium | \$100-300 | Sibuk (45s) |
| 5 - Raja | Catering, Ekspor | \$300-1000 | Gila (30s) |

### 🏆 Milestone & Achievement

| Achievement | Kondisi | Reward |
|---|---|---|
| 🥇 Tetes Pertama | Perah susu pertama kali | Tutorial selesai |
| 📦 Pengiriman Pertama | Kirim pesanan pertama | +\$50 bonus |
| 🐄 Juragan 5 Sapi | Miliki 5 sapi | Unlock Sapi Swiss Brown |
| ⚡ Speed Demon | 5 pesanan dalam 2 menit | +\$200 bonus |
| 🏭 Industrialis | Semua mesin level 3 | Unlock skin peternakan |
| 👑 Raja Dairy | Capai tahap 5 | Ending + New Game+ |

---

## 🏗️ Arsitektur Sistem (Mapping Kitchen Chaos → Godot C#)

### 1. Player Controller & Movement
```
Unity: CharacterController + C#
Godot: CharacterBody3D + C# (.NET)
```
- Gerakan WASD/Arrow keys dengan smooth rotation
- Capsule collision untuk navigasi di peternakan
- Animasi idle, walk, carry

```csharp
// Contoh Player Movement di Godot C#
public partial class Player : CharacterBody3D
{
    [Export] private float _moveSpeed = 7f;
    [Export] private float _rotateSpeed = 10f;
    
    [Signal] public delegate void OnPickupEventHandler();
    [Signal] public delegate void OnDropEventHandler();

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputVector = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Vector3 moveDir = new Vector3(inputVector.X, 0, inputVector.Y).Normalized();
        
        Velocity = moveDir * _moveSpeed;
        MoveAndSlide();
        
        if (moveDir != Vector3.Zero)
        {
            Transform3D transform = Transform;
            Vector3 forward = transform.Basis.Z.Lerp(moveDir, (float)delta * _rotateSpeed).Normalized();
            LookAt(GlobalPosition + forward);
        }
    }
}
```

### 2. Interaction System
```
Unity: Raycast + Interfaces (IHasKitchenObject)
Godot: Area3D (interact zone) + C# Interfaces
```
- Tombol interact (E / Space)
- Highlight objek yang bisa di-interact
- Visual indicator

```csharp
// C# Interface — persis seperti di Unity!
public interface IDairyObjectParent
{
    Transform3D GetDairyObjectFollowTransform();
    void SetDairyObject(DairyObject dairyObject);
    DairyObject GetDairyObject();
    bool HasDairyObject();
    void ClearDairyObject();
}
```

### 3. Sistem Objek (KitchenObject → DairyObject)

```mermaid
classDiagram
    class DairyObject {
        +DairyObjectSO data
        +Node3D followTarget
        +set_dairy_object_parent()
        +get_dairy_object_parent()
    }
    class IDairyObjectParent {
        <<interface>>
        +get_dairy_object_follow_transform()
        +set_dairy_object()
        +get_dairy_object()
        +has_dairy_object()
    }
    class Player {
        +implements IDairyObjectParent
    }
    class BaseStation {
        +implements IDairyObjectParent
    }
    DairyObject --> IDairyObjectParent
    Player ..|> IDairyObjectParent
    BaseStation ..|> IDairyObjectParent
```

### 4. Station Types (Counter → Station)

| Kitchen Chaos Counter | Juragan Sapi Perah Station | Fungsi |
|---|---|---|
| Clear Counter | Meja Kerja | Tempat meletakkan barang |
| Cutting Counter | Stasiun Pemerahan | Memerah susu dari sapi |
| Stove Counter | Mesin Pasteurisasi | Memproses susu mentah → susu pasteurisasi |
| Stove Counter (alt) | Mesin Fermentasi | Susu → Yogurt / Keju |
| Plates Counter | Stasiun Pengemasan | Mengemas produk ke dalam kemasan |
| Delivery Counter | Kios Penjualan / Truk | Mengirim pesanan yang sudah jadi |
| Trash Counter | Tempat Limbah | Membuang produk gagal |
| Container Counter | Kandang Sapi | Sumber susu mentah |

### 5. Processing State Machine

```mermaid
stateDiagram-v2
    [*] --> SapiDiKandang : Mulai
    SapiDiKandang --> SusuMentah : Memerah (interact berulang)
    SusuMentah --> Pasteurisasi : Masukkan ke Mesin Pasteurisasi
    Pasteurisasi --> SusuSegar : Timer selesai
    Pasteurisasi --> SusuGosong : Timer terlalu lama (burned!)
    SusuMentah --> Fermentasi : Masukkan ke Mesin Fermentasi
    Fermentasi --> Yogurt : Timer selesai (short)
    Fermentasi --> Keju : Timer selesai (long)
    SusuSegar --> Dikemas : Stasiun Pengemasan
    Yogurt --> Dikemas : Stasiun Pengemasan
    Keju --> Dikemas : Stasiun Pengemasan
    Dikemas --> Dikirim : Kios Penjualan
```

```csharp
// Contoh State Machine Pasteurisasi di Godot C#
public partial class PasteurizationStation : BaseStation
{
    public enum State { Idle, Processing, Done, Burned }
    
    [Signal] public delegate void OnStateChangedEventHandler(int newState);
    [Signal] public delegate void OnProgressChangedEventHandler(float progress);
    
    private State _currentState = State.Idle;
    private float _processingTimer;
    
    [Export] private float _processingTime = 5f;    // Bisa berubah sesuai upgrade level!
    [Export] private float _burnTime = 8f;
    [Export] private int _upgradeLevel = 1;
    
    public override void _Process(double delta)
    {
        if (_currentState == State.Processing)
        {
            _processingTimer += (float)delta;
            EmitSignal(SignalName.OnProgressChanged, _processingTimer / _processingTime);
            
            if (_processingTimer >= _processingTime)
            {
                _currentState = State.Done;
                EmitSignal(SignalName.OnStateChanged, (int)_currentState);
            }
        }
        else if (_currentState == State.Done && _upgradeLevel < 3) // Lv.3 = auto-stop!
        {
            _processingTimer += (float)delta;
            if (_processingTimer >= _burnTime)
            {
                _currentState = State.Burned;
                EmitSignal(SignalName.OnStateChanged, (int)_currentState);
            }
        }
    }
    
    public void UpgradeStation()
    {
        _upgradeLevel++;
        _processingTime *= 0.75f; // 25% lebih cepat per level
    }
}
```

### 6. Recipe & Order System

**Contoh Pesanan:**
| Pesanan | Bahan yang Dibutuhkan |
|---|---|
| 🥛 Susu Segar 1L | Susu Mentah → Pasteurisasi → Kemas botol |
| 🧀 Keju Sapi | Susu Mentah → Fermentasi (lama) → Kemas |
| 🍦 Yogurt Cup | Susu Mentah → Fermentasi (singkat) → Kemas |
| 📦 Paket Dairy Deluxe | Susu Segar + Keju + Yogurt → Kemas box |

### 7. Scoring & Timer
- Timer countdown (mirip Kitchen Chaos)
- Pesanan muncul random dari recipe list
- Skor berdasarkan pesanan yang berhasil dikirim
- Bonus speed jika cepat
- Penalti jika susu gosong / pesanan expired

---

## 📁 Struktur Project Godot C#

```
juragan-sapi-perah/
├── project.godot
├── JuraganSapiPerah.sln          # C# Solution (auto-generated)
├── JuraganSapiPerah.csproj       # C# Project (auto-generated)
├── Assets/
│   ├── Models/                   # 3D models (.glb/.gltf)
│   │   ├── Player/
│   │   ├── Cow/
│   │   ├── Stations/
│   │   └── Products/
│   ├── Textures/
│   ├── Audio/
│   │   ├── SFX/
│   │   └── Music/
│   └── Fonts/
├── Scenes/
│   ├── Main/
│   │   ├── MainMenu.tscn
│   │   ├── GameScene.tscn
│   │   ├── Shop.tscn             # 🆕 Toko beli/upgrade
│   │   └── GameOver.tscn
│   ├── Player/
│   │   └── Player.tscn
│   ├── Cows/                     # 🆕 Sapi dengan berbagai breed
│   │   ├── BaseCow.tscn
│   │   ├── LocalCow.tscn
│   │   ├── HolsteinCow.tscn
│   │   └── JerseyCow.tscn
│   ├── Stations/
│   │   ├── BaseStation.tscn
│   │   ├── MejaKerja.tscn
│   │   ├── KandangSapi.tscn
│   │   ├── MesinPasteurisasi.tscn
│   │   ├── MesinFermentasi.tscn
│   │   ├── StasiunPengemasan.tscn
│   │   ├── KiosPenjualan.tscn
│   │   ├── TempatLimbah.tscn
│   │   └── Kulkas.tscn           # 🆕 Storage
│   ├── DairyObjects/
│   │   └── DairyObject.tscn
│   └── UI/
│       ├── HUD.tscn
│       ├── OrderUI.tscn
│       ├── ProgressBar.tscn
│       ├── TimerUI.tscn
│       ├── ShopUI.tscn           # 🆕 UI Toko
│       ├── UpgradeUI.tscn        # 🆕 UI Upgrade
│       └── MoneyDisplay.tscn     # 🆕 Tampilan uang
├── Scripts/
│   ├── Player/
│   │   └── Player.cs
│   ├── Cows/                     # 🆕
│   │   ├── BaseCow.cs
│   │   └── CowData.cs
│   ├── Stations/
│   │   ├── BaseStation.cs
│   │   ├── IUpgradeable.cs       # 🆕 Interface upgrade
│   │   ├── KandangSapi.cs
│   │   ├── MesinPasteurisasi.cs
│   │   ├── MesinFermentasi.cs
│   │   ├── StasiunPengemasan.cs
│   │   ├── KiosPenjualan.cs
│   │   └── TempatLimbah.cs
│   ├── DairyObjects/
│   │   ├── DairyObject.cs
│   │   └── IDairyObjectParent.cs
│   ├── Economy/                  # 🆕 Sistem ekonomi
│   │   ├── WalletManager.cs
│   │   ├── ShopManager.cs
│   │   ├── UpgradeManager.cs
│   │   └── PriceConfig.cs
│   ├── Progression/              # 🆕 Sistem progression
│   │   ├── ProgressionManager.cs
│   │   ├── AchievementManager.cs
│   │   └── SaveLoadManager.cs
│   ├── Managers/
│   │   ├── GameManager.cs
│   │   ├── OrderManager.cs
│   │   ├── SoundManager.cs
│   │   └── ScoreManager.cs
│   └── UI/
│       ├── HUD.cs
│       ├── OrderUI.cs
│       ├── ShopUI.cs             # 🆕
│       └── UpgradeUI.cs          # 🆕
└── Resources/
    ├── DairyObjects/             # Godot Resources (= Unity ScriptableObjects)
    │   ├── SusuMentah.tres
    │   ├── SusuSegar.tres
    │   ├── Yogurt.tres
    │   ├── Keju.tres
    │   └── KemasanSusu.tres
    ├── Recipes/
    │   ├── RecipeSusuSegar.tres
    │   ├── RecipeKeju.tres
    │   ├── RecipeYogurt.tres
    │   └── RecipePaketDeluxe.tres
    ├── CowBreeds/                # 🆕
    │   ├── SapiLokal.tres
    │   ├── SapiHolstein.tres
    │   ├── SapiJersey.tres
    │   └── SapiSimmental.tres
    ├── Upgrades/                 # 🆕
    │   ├── PasteurisasiUpgrades.tres
    │   ├── FermentasiUpgrades.tres
    │   └── PemerahanUpgrades.tres
    └── ShopItems/                # 🆕
        ├── ShopCows.tres
        └── ShopEquipment.tres
```

---

## 🔄 Mapping Unity C# → Godot C# (Sangat Mirip!)

> [!TIP]
> Karena kamu pakai C# di Godot, transisi dari tutorial Unity akan **jauh lebih mudah**. Syntax hampir identik — yang berbeda hanya API/class names.

| Unity C# | Godot C# | Catatan |
|---|---|---|
| `class : MonoBehaviour` | `partial class : Node3D` | Harus pakai `partial` di Godot |
| `void Start()` | `override void _Ready()` | Lifecycle method |
| `void Update()` | `override void _Process(double delta)` | Per-frame update |
| `void FixedUpdate()` | `override void _PhysicsProcess(double delta)` | Physics update |
| `[SerializeField]` | `[Export]` | Expose ke Inspector |
| `GetComponent<T>()` | `GetNode<T>("path")` | Node tree-based |
| `Instantiate(prefab)` | `scene.Instantiate<T>()` | PackedScene system |
| `Destroy(gameObject)` | `QueueFree()` | Safe destruction |
| `event Action` | `[Signal] delegate void EventHandler()` | Signal system |
| `event += handler` | `SignalName.Event += handler` | Mirip! |
| `ScriptableObject` | `Resource` (C# class) | Data container |
| `transform.position` | `GlobalPosition` / `Position` | Property access |
| `transform.parent` | `GetParent()` / `Reparent()` | Tree-based |
| `Physics.Raycast()` | `GetWorld3D().DirectSpaceState.IntersectRay()` | Physics query |
| `Debug.Log()` | `GD.Print()` | Console output |
| `[Header("Group")]` | `[ExportGroup("Group")]` | Inspector grouping |
| `Coroutine` | `async Task` / `await ToSignal()` | Modern async |
| `DontDestroyOnLoad` | `Autoload` (project settings) | Global singleton |

### Contoh Perbandingan Side-by-Side

````carousel
```csharp
// ===== UNITY C# =====
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    
    public static event System.Action OnPickup;
    
    private void Start()
    {
        Debug.Log("Player ready!");
    }
    
    private void Update()
    {
        Vector2 input = new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );
        Vector3 moveDir = new Vector3(input.x, 0, input.y);
        transform.position += moveDir * moveSpeed * Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnPickup?.Invoke();
        }
    }
}
```
<!-- slide -->
```csharp
// ===== GODOT C# =====
using Godot;

public partial class Player : CharacterBody3D
{
    [Export] private float _moveSpeed = 7f;
    
    [Signal] public delegate void OnPickupEventHandler();
    
    public override void _Ready()
    {
        GD.Print("Player ready!");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector(
            "move_left", "move_right",
            "move_up", "move_down"
        );
        Vector3 moveDir = new Vector3(input.X, 0, input.Y);
        Velocity = moveDir * _moveSpeed;
        MoveAndSlide();
        
        if (Input.IsActionJustPressed("interact"))
        {
            EmitSignal(SignalName.OnPickup);
        }
    }
}
```
````

---

## 📋 Tahapan Pengembangan (12 Minggu)

### Phase 1: Foundation (Week 1-2)
- [x] Game Design Document
- [ ] Setup Godot 4.7.2 C# project + folder structure
- [ ] Input mapping (WASD, interact, alt-interact)
- [ ] Player controller (movement + rotation + collision)
- [ ] Basic 3D environment (placeholder boxes)
- [ ] Camera setup (top-down isometric / Kitchen Chaos style)
- [ ] Interaction system (raycast + highlight)

### Phase 2: Core Mechanics (Week 3-4)
- [ ] DairyObject system (pick up / drop / parent switching)
- [ ] IDairyObjectParent interface
- [ ] Base Station class
- [ ] Meja Kerja (clear counter equivalent)
- [ ] Kandang Sapi (container counter → sumber susu)
- [ ] Stasiun Pemerahan (cutting counter → memerah susu)
- [ ] Mesin Pasteurisasi (stove → with state machine)

### Phase 3: Advanced Mechanics (Week 5-6)
- [ ] Mesin Fermentasi (stove variant)
- [ ] Stasiun Pengemasan (plates counter)
- [ ] Kios Penjualan (delivery counter)
- [ ] Tempat Limbah (trash)
- [ ] Recipe system (Resource-based)
- [ ] Order Manager (random order spawning)

### Phase 4: 💰 Economy & Progression — BARU! (Week 7-8)
- [ ] WalletManager (sistem uang)
- [ ] Toko / Shop system
- [ ] Sistem beli sapi baru
- [ ] Sistem beli peralatan baru
- [ ] Upgrade system (per station, 3 level)
- [ ] Cow care system (makan, bersih, mandi)
- [ ] Cow leveling system
- [ ] Progression stages (Pemula → Raja Dairy)
- [ ] Save/Load game data
- [ ] Achievement system

### Phase 5: UI & Polish (Week 9-10)
- [ ] HUD (timer, score, uang)
- [ ] Order list UI
- [ ] Progress bars (pemerahan, pasteurisasi, fermentasi)
- [ ] Warning indicators (susu hampir gosong!)
- [ ] Shop UI (beli/upgrade menu)
- [ ] Upgrade confirmation dialog
- [ ] Main Menu
- [ ] Game Over screen + statistics
- [ ] Sound effects & music

### Phase 6: Art & Final Polish (Week 11-12)
- [ ] 3D models (low poly farm style)
- [ ] Textures & materials
- [ ] Particle effects (steam, splash, coins)
- [ ] Juice/feel (screen shake, animations)
- [ ] Tutorial/onboarding
- [ ] Cow animations (idle, eating, milking)
- [ ] Playtesting & balancing economy
- [ ] Build & export

---

## ⚡ Keuntungan Godot C# vs Unity untuk Project Ini

| Aspek | Godot C# | Unity C# |
|---|---|---|
| **Harga** | 100% gratis, open source, no royalty | Free tier terbatas, runtime fee controversy |
| **Ukuran engine** | ~120MB (mono) | ~10GB+ |
| **Bahasa** | C# (sama!) | C# (sama!) |
| **Learning curve** | Tutorial Kitchen Chaos bisa di-adapt | Tutorial langsung tersedia |
| **Scene system** | Sangat fleksibel, reusable | Prefab system lebih kaku |
| **Signals** | Built-in + C# events | C# events |
| **Export** | Gratis ke semua platform | Beberapa platform butuh license |
| **Interface support** | Full C# interfaces ✅ | Full C# interfaces ✅ |
| **Community** | Berkembang pesat, C# support makin baik | Lebih besar tapi declining trust |

> [!IMPORTANT]
> **Karena kamu memilih C#, 90% kode dari tutorial Kitchen Chaos bisa langsung di-adapt** — yang perlu diubah hanya API calls (misal `MonoBehaviour` → `Node3D`, `SerializeField` → `Export`). Logic dan arsitekturnya identik!

---

## 🔧 Setup Awal yang Diperlukan

### Yang Sudah Ready ✅
1. ✅ .NET SDK 10.0
2. ✅ Godot 4.7.2 Mono (C# version)

### Yang Perlu Dilakukan
1. 📁 Pindahkan Godot ke folder permanen:
   ```
   C:\Users\josapton\Downloads\Godot_v4.7.2-stable_mono_win64\
   → Pindah ke: C:\Godot\ (atau lokasi pilihan kamu)
   ```
2. 🔧 Setup External Editor (opsional tapi recommended):
   - **Visual Studio 2022** atau **VS Code** + C# extension
   - Di Godot: Editor → Editor Settings → Dotnet → Editor → pilih editor
3. 🎮 Buat project baru dari Godot dengan template "Compatibility" atau "Forward+"

---

## 🎯 Langkah Selanjutnya

Siap untuk mulai coding? Berikut opsi yang bisa kita kerjakan:

1. **Setup project Godot C#** — Buat project + folder structure + .csproj
2. **Player Controller** — Movement, rotation, collision detection (C#)
3. **Interaction System** — Pick up, drop, interact dengan station (C#)
4. **Full Phase 1** — Semua fondasi sekaligus

Pilih mana yang mau dikerjakan duluan! 🚀
