using Godot;

/// <summary>
/// KandangSapi — sumber susu mentah. Pemain berinteraksi untuk mendapatkan susu.
/// Mirip dengan ContainerCounter di Kitchen Chaos (Unity).
/// Bisa di-upgrade dari Sapi Lokal → Sapi Holstein → Sapi Simmental untuk bonus kualitas susu!
/// </summary>
public partial class KandangSapi : BaseStation, IUpgradeable
{
    /// <summary>DairyObjectSO yang akan di-spawn (Susu Mentah).</summary>
    [Export] private DairyObjectSO _susuMentahSO;

    private int _upgradeLevel = 1;
    private Label3D _stationLabel;
    private Node3D _cowVisual;
    private float _cowAnimTimer;

    public int UpgradeLevel => _upgradeLevel;
    public int MaxUpgradeLevel => 3;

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
            _cowVisual.Position = new Vector3(0, 1.02f + Mathf.Sin(_cowAnimTimer) * 0.03f, 0);
        }
    }

    /// <summary>
    /// Interaksi utama (tombol E):
    /// - Jika player kosong → spawn susu mentah (dengan bonus kualitas sesuai breed sapi)
    /// </summary>
    public override void Interact(Player player)
    {
        if (!player.HasDairyObject())
        {
            if (_susuMentahSO != null && _susuMentahSO.Prefab != null)
            {
                int qualityBonus = GetQualityBonus();
                DairyObject.SpawnDairyObject(_susuMentahSO, player, qualityBonus);
                SoundManager.Instance?.Play("milk");
                GD.Print($"[{Name}] {GetBreedName()} diperah! Susu mentah (+${qualityBonus} kualitas) diberikan ke player");
            }
            else
            {
                GD.PrintErr($"[{Name}] SusuMentahSO atau Prefab belum di-set!");
            }
        }
        else
        {
            GD.Print($"[{Name}] Player sudah membawa barang, tidak bisa memerah");
        }
    }

    private int GetQualityBonus() => _upgradeLevel switch
    {
        2 => 10,
        3 => 25,
        _ => 0
    };

    private string GetBreedName() => _upgradeLevel switch
    {
        2 => "Sapi Holstein",
        3 => "Sapi Simmental",
        _ => "Sapi Lokal"
    };

    private void UpdateLabel()
    {
        if (_stationLabel != null)
        {
            _stationLabel.Text = $"🐄 {GetBreedName()}\n(Lv.{_upgradeLevel})";
        }
    }

    // ========== IUpgradeable IMPLEMENTATION ==========

    public string GetUpgradeTitle() => $"Upgrade {Name} ({GetBreedName()})";

    public string GetUpgradeDescription() => _upgradeLevel switch
    {
        1 => "Beli Sapi Holstein (+$10 kualitas tiap produk)",
        2 => "Beli Sapi Simmental (+$25 kualitas tiap produk)",
        _ => "Breed Sapi Terbaik (MAX)"
    };

    public int GetUpgradeCost() => _upgradeLevel switch
    {
        1 => 100,
        2 => 250,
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
