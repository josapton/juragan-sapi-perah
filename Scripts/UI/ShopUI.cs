using Godot;
using System.Collections.Generic;

/// <summary>
/// ShopUI — UI Toko Upgrade untuk membeli upgrade mesin, breed sapi, dan sepatu boot player.
/// Dibuka/tutup dengan tombol B atau tombol Toko di HUD.
/// </summary>
public partial class ShopUI : CanvasLayer
{
    private PanelContainer _shopPanel;
    private Label _shopMoneyLabel;
    private Label _shopStageLabel;
    private VBoxContainer _itemsContainer;
    private Button _closeButton;
    private Button _resetSaveButton;

    private readonly List<IUpgradeable> _upgradeables = new();

    public override void _Ready()
    {
        _shopPanel = GetNodeOrNull<PanelContainer>("CenterContainer/ShopPanel");
        _shopMoneyLabel = FindChild("ShopMoneyLabel", true, false) as Label;
        _shopStageLabel = FindChild("ShopStageLabel", true, false) as Label;
        _itemsContainer = FindChild("ItemsContainer", true, false) as VBoxContainer;
        _closeButton = FindChild("CloseButton", true, false) as Button;
        _resetSaveButton = FindChild("ResetSaveButton", true, false) as Button;

        if (_closeButton != null)
        {
            _closeButton.Pressed += OnClosePressed;
        }

        if (_resetSaveButton != null)
        {
            _resetSaveButton.Pressed += () =>
            {
                Visible = false;
                GameManager.Instance?.ResetProgress();
            };
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += OnGameStateChanged;
            GameManager.Instance.OnMoneyChanged += _ => RefreshShop();
        }

        Visible = false;
    }

    private void OnGameStateChanged(int newState)
    {
        var state = (GameManager.GameState)newState;
        Visible = state == GameManager.GameState.Shopping;

        if (Visible)
        {
            DiscoverUpgradeables();
            RefreshShop();
        }
    }

    private void DiscoverUpgradeables()
    {
        _upgradeables.Clear();

        Node stationsNode = GetTree().Root.GetNodeOrNull("GameScene/Stations");
        if (stationsNode != null)
        {
            foreach (Node child in stationsNode.GetChildren())
            {
                if (child is IUpgradeable upgradeable)
                {
                    _upgradeables.Add(upgradeable);
                }
            }
        }

        if (Player.Instance is IUpgradeable playerUpgrade)
        {
            _upgradeables.Add(playerUpgrade);
        }
    }

    private void RefreshShop()
    {
        if (!Visible || _itemsContainer == null) return;

        if (_shopMoneyLabel != null)
        {
            _shopMoneyLabel.Text = $"💰 Uang: ${GameManager.Instance?.Money ?? 0}";
        }

        if (_shopStageLabel != null)
        {
            int stage = GameManager.Instance?.CurrentStage ?? 1;
            string stageName = GameManager.Instance?.GetStageName() ?? "Peternak Pemula";
            _shopStageLabel.Text = $"🏆 Tahap {stage}: {stageName}";
        }

        // Bersihkan daftar lama
        foreach (Node child in _itemsContainer.GetChildren())
        {
            child.QueueFree();
        }

        int currentMoney = GameManager.Instance?.Money ?? 0;

        foreach (IUpgradeable item in _upgradeables)
        {
            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 16);

            var infoBox = new VBoxContainer();
            infoBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

            var titleLabel = new Label();
            titleLabel.Text = item.GetUpgradeTitle();
            titleLabel.AddThemeFontSizeOverride("font_size", 20);

            var descLabel = new Label();
            descLabel.Text = item.GetUpgradeDescription();
            descLabel.AddThemeFontSizeOverride("font_size", 14);
            descLabel.Modulate = new Color(0.85f, 0.85f, 0.85f);

            infoBox.AddChild(titleLabel);
            infoBox.AddChild(descLabel);

            var buyButton = new Button();
            buyButton.CustomMinimumSize = new Vector2(150, 44);
            if (item.IsMaxLevel())
            {
                buyButton.Text = "MAX";
                buyButton.Disabled = true;
            }
            else
            {
                int cost = item.GetUpgradeCost();
                bool isNewPurchase = (item is StasiunPemrosesan sp && !sp.IsPurchased)
                    || (item is Kulkas k && !k.IsPurchased);
                buyButton.Text = isNewPurchase ? $"Beli (${cost})" : $"Upgrade (${cost})";
                buyButton.Disabled = currentMoney < cost;
                IUpgradeable target = item;
                buyButton.Pressed += () =>
                {
                    if (target.TryUpgrade())
                    {
                        AchievementManager.TryUnlock("upgrade_first");
                        RefreshShop();
                    }
                };
            }

            row.AddChild(infoBox);
            row.AddChild(buyButton);
            _itemsContainer.AddChild(row);
        }

        // Tampilkan daftar Achievement di bawah item toko
        var achHeader = new Label();
        achHeader.Text = "\n🏆 Pencapaian (Achievements)";
        achHeader.AddThemeFontSizeOverride("font_size", 22);
        _itemsContainer.AddChild(achHeader);

        foreach (var ach in AchievementManager.AllAchievements)
        {
            bool unlocked = AchievementManager.IsUnlocked(ach.Id);
            var achLabel = new Label();
            achLabel.Text = unlocked
                ? $"✅ {ach.Title} — {ach.Description} (Hadiah: +${ach.Reward})"
                : $"🔒 {ach.Title} — {ach.Description} (Hadiah: +${ach.Reward})";
            achLabel.AddThemeFontSizeOverride("font_size", 15);
            achLabel.Modulate = unlocked ? new Color(0.55f, 1f, 0.6f) : new Color(0.7f, 0.7f, 0.7f);
            _itemsContainer.AddChild(achLabel);
        }
    }

    private void OnClosePressed()
    {
        GameManager.Instance?.ToggleShop();
    }

    public override void _ExitTree()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= OnGameStateChanged;
        }
    }
}
