using Godot;
using System.Collections.Generic;

/// <summary>
/// Kulkas — Cold Storage untuk menyimpan beberapa produk dairy sementara.
/// Dapat dibeli di Toko ($200) dan di-upgrade kapasitasnya (3 → 6 → 10 slot).
/// </summary>
public partial class Kulkas : BaseStation, IUpgradeable
{
    [Export] public bool IsPurchased { get; set; } = false;
    [Export] public int PurchaseCost { get; set; } = 200;

    private readonly Queue<(DairyObjectSO so, int qualityBonus)> _storedItems = new();
    private int _upgradeLevel = 1;
    private Label3D _stationLabel;

    public int UpgradeLevel => _upgradeLevel;
    public int MaxUpgradeLevel => 3;

    public override void _Ready()
    {
        base._Ready();
        _stationLabel = GetNodeOrNull<Label3D>("StationLabel");
        ApplyPurchasedState();
        UpdateLabel();
    }

    public void ApplyPurchasedState()
    {
        Visible = IsPurchased;
        CollisionLayer = IsPurchased ? 4u : 0u;
    }

    public void UnlockStation()
    {
        IsPurchased = true;
        ApplyPurchasedState();
        UpdateLabel();
    }

    private int GetCapacity() => _upgradeLevel switch
    {
        2 => 6,
        3 => 10,
        _ => 3
    };

    public override void Interact(Player player)
    {
        if (!IsPurchased) return;

        if (player.HasDairyObject())
        {
            DairyObject playerObj = player.GetDairyObject();

            // Jika player pegang PaketDairy, coba masukkan item teratas dari kulkas ke paket
            if (playerObj.TryGetPaket(out PaketDairy paket))
            {
                if (_storedItems.Count > 0)
                {
                    var next = _storedItems.Peek();
                    if (paket.TryAddIngredient(next.so))
                    {
                        _storedItems.Dequeue();
                        paket.QualityBonus += next.qualityBonus;
                        SoundManager.Instance?.Play("pickup");
                        UpdateLabel();
                    }
                }
                return;
            }

            if (playerObj.DairyObjectSO.ObjectName == "Susu Gosong")
            {
                GameManager.Instance?.ShowNotification("⚠️ Jangan simpan Susu Gosong di kulkas!");
                return;
            }

            if (_storedItems.Count >= GetCapacity())
            {
                GameManager.Instance?.ShowNotification($"🧊 Kulkas penuh! ({_storedItems.Count}/{GetCapacity()})");
                return;
            }

            _storedItems.Enqueue((playerObj.DairyObjectSO, playerObj.QualityBonus));
            playerObj.DestroySelf();
            SoundManager.Instance?.Play("drop");
            UpdateLabel();
            GD.Print($"[Kulkas] Disimpan ({_storedItems.Count}/{GetCapacity()})");
        }
        else
        {
            if (_storedItems.Count == 0)
            {
                GD.Print("[Kulkas] Kulkas kosong!");
                return;
            }

            var item = _storedItems.Dequeue();
            DairyObject.SpawnDairyObject(item.so, player, item.qualityBonus);
            SoundManager.Instance?.Play("pickup");
            UpdateLabel();
            GD.Print($"[Kulkas] Mengambil {item.so.ObjectName} (sisa {_storedItems.Count}/{GetCapacity()})");
        }
    }

    private void UpdateLabel()
    {
        if (_stationLabel == null) return;
        string nextHint = _storedItems.Count > 0 ? $"\nBerikutnya: {_storedItems.Peek().so.ObjectName}" : "\n(Kosong)";
        _stationLabel.Text = $"🧊 Kulkas ({_storedItems.Count}/{GetCapacity()}) Lv.{_upgradeLevel}{nextHint}";
    }

    // ========== IUpgradeable IMPLEMENTATION ==========

    public string GetUpgradeTitle()
    {
        if (!IsPurchased) return "🆕 Beli Kulkas (Cold Storage)";
        return $"Kulkas Cold Storage (Lv.{_upgradeLevel})";
    }

    public string GetUpgradeDescription()
    {
        if (!IsPurchased) return "Simpan hingga 3 produk dairy sementara";
        return _upgradeLevel switch
        {
            1 => "Perbesar kapasitas penyimpanan (3 → 6 slot)",
            2 => "Kapasitas maksimal industri (6 → 10 slot)",
            _ => "Kapasitas Maksimal (10 slot)"
        };
    }

    public int GetUpgradeCost()
    {
        if (!IsPurchased) return PurchaseCost;
        return _upgradeLevel switch
        {
            1 => 120,
            2 => 250,
            _ => 0
        };
    }

    public bool IsMaxLevel() => IsPurchased && _upgradeLevel >= MaxUpgradeLevel;

    public bool TryUpgrade()
    {
        if (IsMaxLevel() || GameManager.Instance == null) return false;

        int cost = GetUpgradeCost();
        if (!IsPurchased)
        {
            if (GameManager.Instance.SpendMoney(cost))
            {
                UnlockStation();
                SoundManager.Instance?.Play("upgrade");
                GameManager.Instance.ShowNotification("🧊 Kulkas berhasil dibeli!");
                return true;
            }
            return false;
        }

        if (GameManager.Instance.SpendMoney(cost))
        {
            _upgradeLevel++;
            UpdateLabel();
            SoundManager.Instance?.Play("upgrade");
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
