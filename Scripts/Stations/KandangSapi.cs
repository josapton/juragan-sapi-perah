using Godot;

/// <summary>
/// KandangSapi — sumber susu mentah dengan sistem Perawatan Sapi & Leveling.
/// - Tekan E: Perah susu (mendapat Susu Mentah + bonus kualitas sesuai breed & level sapi)
/// - Tekan F: Rawat sapi (beri makan & bersihkan kandang) untuk menjaga kebersihan 100%
/// </summary>
public partial class KandangSapi : BaseStation, IUpgradeable
{
    [Export] private DairyObjectSO _susuMentahSO;

    private int _upgradeLevel = 1;
    private int _cowLevel = 1;
    private int _milkCount = 0;
    private int _cleanliness = 100; // 0..100
    private float _autoMilkTimer = 0f;
    private const float AutoMilkInterval = 5f;
    private Label3D _stationLabel;
    private Node3D _cowVisual;
    private float _cowAnimTimer;

    public int UpgradeLevel => _upgradeLevel;
    public int MaxUpgradeLevel => 4;

    public override void _Ready()
    {
        base._Ready();

        if (_susuMentahSO == null)
        {
            _susuMentahSO = GD.Load<DairyObjectSO>("res://Resources/DairyObjects/SusuMentah.tres");
            if (_susuMentahSO == null)
            {
                GD.PrintErr($"[{Name}] Tidak bisa load SusuMentah.tres!");
            }
        }

        _stationLabel = GetNodeOrNull<Label3D>("StationLabel");
        _cowVisual = GetNodeOrNull<Node3D>("CowVisual");
        _cowAnimTimer = (float)GD.RandRange(0.0, 3.14);
        UpdateLabel();
    }

    public override void _Process(double delta)
    {
        if (_cowVisual != null)
        {
            _cowAnimTimer += (float)delta * 2.2f;
            _cowVisual.Position = new Vector3(0, 0.70f + Mathf.Sin(_cowAnimTimer) * 0.025f, 0);
        }

        // Lv.4: Mesin Perah Otomatis — otomatis menghasilkan Susu Mentah di hold point setiap 5 detik
        if (_upgradeLevel >= 4 && GameManager.Instance != null && GameManager.Instance.IsGamePlaying())
        {
            if (!HasDairyObject() && _susuMentahSO != null && _susuMentahSO.Prefab != null)
            {
                _autoMilkTimer += (float)delta;
                if (_autoMilkTimer >= AutoMilkInterval)
                {
                    _autoMilkTimer = 0f;
                    int qualityBonus = GetQualityBonus();
                    DairyObject.SpawnDairyObject(_susuMentahSO, this, qualityBonus);
                    OnMilkProduced();
                }
            }
            else
            {
                _autoMilkTimer = 0f;
            }
        }
    }

    /// <summary>Tombol E: Ambil susu hasil auto-perah (jika ada) atau perah manual.</summary>
    public override void Interact(Player player)
    {
        if (!player.HasDairyObject())
        {
            if (HasDairyObject())
            {
                // Ambil susu yang sudah diperah otomatis oleh mesin
                GetDairyObject().SetDairyObjectParent(player);
                _autoMilkTimer = 0f;
                SoundManager.Instance?.Play("pickup");
                GD.Print($"[{Name}] Mengambil Susu Mentah hasil Auto-Perah!");
                return;
            }

            if (_susuMentahSO != null && _susuMentahSO.Prefab != null)
            {
                int qualityBonus = GetQualityBonus();
                DairyObject.SpawnDairyObject(_susuMentahSO, player, qualityBonus);
                SoundManager.Instance?.Play("milk");
                OnMilkProduced();
                GD.Print($"[{Name}] {GetBreedName()} (Cow Lv.{_cowLevel}) diperah! Bonus +${qualityBonus}, Kebersihan {_cleanliness}%");
            }
        }
        else
        {
            GD.Print($"[{Name}] Player sudah membawa barang, tidak bisa memerah");
        }
    }

    private void OnMilkProduced()
    {
        AchievementManager.TryUnlock("first_milk");

        _milkCount++;
        if (_cowLevel < 5 && _milkCount % 5 == 0)
        {
            _cowLevel++;
            GameManager.Instance?.ShowNotification($"🐄 {GetBreedName()} naik ke Cow Lv.{_cowLevel}!");
        }

        // Mesin Perah Otomatis menjaga kebersihan lebih baik (turun 8% vs 15%)
        int drop = _upgradeLevel >= 4 ? 8 : 15;
        _cleanliness = Mathf.Max(0, _cleanliness - drop);
        UpdateLabel();
    }

    /// <summary>Tombol F: Rawat sapi (beri makan & bersihkan kandang).</summary>
    public override void InteractAlternate(Player player)
    {
        if (_cleanliness >= 100)
        {
            GD.Print($"[{Name}] Kandang sudah bersih & sapi sudah kenyang!");
            return;
        }

        _cleanliness = 100;
        UpdateLabel();
        SoundManager.Instance?.Play("pickup");
        AchievementManager.TryUnlock("first_care");
        GameManager.Instance?.ShowNotification($"🧼 {GetBreedName()} bersih & senang!");
        GD.Print($"[{Name}] Sapi dirawat! Kebersihan kembali 100%");
    }

    private int GetQualityBonus()
    {
        int breedBonus = _upgradeLevel switch
        {
            2 => 10,
            >= 3 => 25,
            _ => 0
        };
        int levelBonus = (_cowLevel - 1) * 3;
        int total = breedBonus + levelBonus;

        // Jika kandang kotor (<30%), bonus berkurang setengahnya
        if (_cleanliness < 30)
        {
            total /= 2;
        }
        return total;
    }

    private string GetBreedName() => _upgradeLevel switch
    {
        2 => "Sapi Holstein",
        3 => "Sapi Simmental",
        4 => "Simmental + Auto-Perah",
        _ => "Sapi Lokal"
    };

    private void UpdateLabel()
    {
        if (_stationLabel == null) return;

        string autoTag = _upgradeLevel >= 4 ? " 🤖" : "";
        if (_cleanliness < 30)
        {
            _stationLabel.Modulate = new Color(1f, 0.45f, 0.2f);
            _stationLabel.Text = $"🐄 {GetBreedName()}{autoTag} (Lv.{_cowLevel})\n⚠️ Kotor ({_cleanliness}%) [F] Rawat";
        }
        else
        {
            _stationLabel.Modulate = new Color(1f, 1f, 1f);
            _stationLabel.Text = $"🐄 {GetBreedName()}{autoTag} (Lv.{_cowLevel})\nKebersihan: {_cleanliness}% [F]";
        }
    }

    // ========== IUpgradeable IMPLEMENTATION ==========

    public string GetUpgradeTitle() => $"Upgrade {Name} ({GetBreedName()})";

    public string GetUpgradeDescription() => _upgradeLevel switch
    {
        1 => "Beli Sapi Holstein (+$10 kualitas tiap produk)",
        2 => "Beli Sapi Simmental (+$25 kualitas tiap produk)",
        3 => "Pasang Mesin Perah Otomatis (otomatis siapkan susu tiap 5s!)",
        _ => "Kandang & Mesin Perah Terbaik (MAX)"
    };

    public int GetUpgradeCost() => _upgradeLevel switch
    {
        1 => 100,
        2 => 250,
        3 => 450,
        _ => 0
    };

    public bool IsMaxLevel() => _upgradeLevel >= MaxUpgradeLevel;

    public bool TryUpgrade()
    {
        if (IsMaxLevel() || GameManager.Instance == null) return false;

        int cost = GetUpgradeCost();
        if (GameManager.Instance.SpendMoney(cost))
        {
            _upgradeLevel++;
            UpdateLabel();
            SoundManager.Instance?.Play("upgrade");
            GD.Print($"[{Name}] Upgraded ke Lv.{_upgradeLevel}: {GetBreedName()}!");
            return true;
        }
        return false;
    }

    public void SetUpgradeLevel(int level)
    {
        _upgradeLevel = Mathf.Clamp(level, 1, MaxUpgradeLevel);
        UpdateLabel();
    }
}
