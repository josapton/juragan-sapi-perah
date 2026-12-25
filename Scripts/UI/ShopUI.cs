using Godot;
using System.Collections.Generic;

/// <summary>
/// ShopUI — UI Toko Upgrade dengan kartu depth shadow, highlight item yang mampu dibeli,
/// daftar pencapaian, navigasi keyboard/gamepad, dan animasi pop-in halus.
/// </summary>
public partial class ShopUI : CanvasLayer
{
    private Control _dimBackground;
    private PanelContainer _shopPanel;
    private Label _shopMoneyLabel;
    private Label _shopStageLabel;
    private VBoxContainer _itemsContainer;
    private Button _closeButton;
    private Button _resetSaveButton;

    private StyleBoxFlat _rowAffordableStyle;
    private StyleBoxFlat _rowCardStyle;
    private StyleBoxFlat _rowMaxStyle;
    private StyleBoxFlat _achUnlockedStyle;
    private StyleBoxFlat _achLockedStyle;
    private Texture2D _checkIcon;
    private Texture2D _lockIcon;
    private Texture2D _trophyIcon;

    private readonly List<IUpgradeable> _upgradeables = new();

    public override void _Ready()
    {
        _dimBackground = GetNodeOrNull<Control>("DimBackground");
        _shopPanel = GetNodeOrNull<PanelContainer>("CenterContainer/ShopPanel");
        _shopMoneyLabel = FindChild("ShopMoneyLabel", true, false) as Label;
        _shopStageLabel = FindChild("ShopStageLabel", true, false) as Label;
        _itemsContainer = FindChild("ItemsContainer", true, false) as VBoxContainer;
        _closeButton = FindChild("CloseButton", true, false) as Button;
        _resetSaveButton = FindChild("ResetSaveButton", true, false) as Button;

        _checkIcon = GD.Load<Texture2D>("res://Assets/Icons/check.svg");
        _lockIcon = GD.Load<Texture2D>("res://Assets/Icons/lock.svg");
        _trophyIcon = GD.Load<Texture2D>("res://Assets/Icons/trophy.svg");

        _rowAffordableStyle = MakeCardStyle(new Color(0.14f, 0.25f, 0.17f, 0.95f), new Color(0.95f, 0.8f, 0.28f, 0.95f));
        _rowCardStyle = MakeCardStyle(new Color(0.15f, 0.18f, 0.2f, 0.92f), new Color(0.32f, 0.4f, 0.36f, 0.72f));
        _rowMaxStyle = MakeCardStyle(new Color(0.13f, 0.16f, 0.15f, 0.78f), new Color(0.36f, 0.56f, 0.4f, 0.55f));
        _achUnlockedStyle = MakeCardStyle(new Color(0.14f, 0.27f, 0.17f, 0.92f), new Color(0.45f, 0.85f, 0.5f, 0.85f));
        _achLockedStyle = MakeCardStyle(new Color(0.14f, 0.16f, 0.18f, 0.85f), new Color(0.32f, 0.35f, 0.38f, 0.65f));

        if (_closeButton != null)
        {
            _closeButton.Pressed += OnClosePressed;
        }

        if (_resetSaveButton != null)
        {
            _resetSaveButton.Pressed += OnResetPressed;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += OnGameStateChanged;
            GameManager.Instance.OnMoneyChanged += OnMoneyChanged;
        }

        Visible = false;
    }

    private static StyleBoxFlat MakeCardStyle(Color bg, Color border)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 3,
            CornerRadiusTopLeft = 12,
            CornerRadiusTopRight = 12,
            CornerRadiusBottomRight = 12,
            CornerRadiusBottomLeft = 12,
            ContentMarginLeft = 18,
            ContentMarginTop = 12,
            ContentMarginRight = 18,
            ContentMarginBottom = 12,
            ShadowColor = new Color(0f, 0f, 0f, 0.28f),
            ShadowSize = 4,
            ShadowOffset = new Vector2(0f, 2f)
        };
    }

    private void PlayOpenAnimation()
    {
        if (_shopPanel == null) return;

        _shopPanel.PivotOffset = _shopPanel.Size * 0.5f;
        _shopPanel.Scale = new Vector2(0.92f, 0.92f);
        _shopPanel.Modulate = new Color(1f, 1f, 1f, 0f);

        var tween = CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(_shopPanel, "scale", Vector2.One, 0.22f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(_shopPanel, "modulate:a", 1f, 0.16f);

        if (_dimBackground != null)
        {
            _dimBackground.Modulate = new Color(1f, 1f, 1f, 0f);
            tween.TweenProperty(_dimBackground, "modulate:a", 1f, 0.16f);
        }
    }

    private void OnMoneyChanged(int _)
    {
        if (Visible)
        {
            RefreshShop(preserveFocus: false);
        }
    }

    private void OnResetPressed()
    {
        Visible = false;
        GameManager.Instance?.ResetProgress();
    }

    private void OnGameStateChanged(int newState)
    {
        var state = (GameManager.GameState)newState;
        Visible = state == GameManager.GameState.Shopping;

        if (Visible)
        {
            DiscoverUpgradeables();
            RefreshShop(preserveFocus: false);
            PlayOpenAnimation();
            _closeButton?.CallDeferred(Control.MethodName.GrabFocus);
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

    private void RefreshShop(bool preserveFocus)
    {
        if (!Visible || _itemsContainer == null) return;

        if (_shopMoneyLabel != null)
        {
            _shopMoneyLabel.Text = $"${GameManager.Instance?.Money ?? 0}";
        }

        if (_shopStageLabel != null)
        {
            int stage = GameManager.Instance?.CurrentStage ?? 1;
            string stageName = GameManager.Instance?.GetStageName() ?? "Peternak Pemula";
            _shopStageLabel.Text = $"Tahap {stage}: {stageName}";
        }

        foreach (Node child in _itemsContainer.GetChildren())
        {
            child.QueueFree();
        }

        int currentMoney = GameManager.Instance?.Money ?? 0;

        foreach (IUpgradeable item in _upgradeables)
        {
            bool isMax = item.IsMaxLevel();
            int cost = isMax ? 0 : item.GetUpgradeCost();
            bool affordable = !isMax && currentMoney >= cost;

            var card = new PanelContainer();
            card.AddThemeStyleboxOverride("panel",
                isMax ? _rowMaxStyle : (affordable ? _rowAffordableStyle : _rowCardStyle));

            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 18);

            var infoBox = new VBoxContainer();
            infoBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            infoBox.AddThemeConstantOverride("separation", 4);

            var titleLabel = new Label();
            titleLabel.Text = affordable ? $"{item.GetUpgradeTitle()}  [SIAP]" : item.GetUpgradeTitle();
            titleLabel.AddThemeFontSizeOverride("font_size", 20);
            if (affordable)
            {
                titleLabel.AddThemeColorOverride("font_color", new Color(1f, 0.94f, 0.55f));
            }

            var descLabel = new Label();
            descLabel.Text = item.GetUpgradeDescription();
            descLabel.AddThemeFontSizeOverride("font_size", 18);
            descLabel.Modulate = new Color(0.84f, 0.88f, 0.84f);
            descLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;

            infoBox.AddChild(titleLabel);
            infoBox.AddChild(descLabel);

            var buyButton = new Button();
            buyButton.CustomMinimumSize = new Vector2(185, 48);
            buyButton.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            if (isMax)
            {
                buyButton.Text = "MAX";
                buyButton.Icon = _checkIcon;
                buyButton.ExpandIcon = true;
                buyButton.Disabled = true;
            }
            else
            {
                bool isNewPurchase = (item is StasiunPemrosesan sp && !sp.IsPurchased)
                    || (item is Kulkas k && !k.IsPurchased);
                buyButton.Text = isNewPurchase ? $"Beli (${cost})" : $"Upgrade (${cost})";
                buyButton.Disabled = !affordable;
                IUpgradeable target = item;
                buyButton.Pressed += () =>
                {
                    if (target.TryUpgrade())
                    {
                        AchievementManager.TryUnlock("upgrade_first");
                        RefreshShop(preserveFocus: false);
                        _closeButton?.GrabFocus();
                    }
                };
            }

            row.AddChild(infoBox);
            row.AddChild(buyButton);
            card.AddChild(row);
            _itemsContainer.AddChild(card);
        }

        // Header Pencapaian dengan SVG Trophy
        var achHeaderRow = new HBoxContainer();
        achHeaderRow.AddThemeConstantOverride("separation", 10);

        var trophyRect = new TextureRect
        {
            Texture = _trophyIcon,
            CustomMinimumSize = new Vector2(28, 28),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        var achHeader = new Label();
        achHeader.Text = "Pencapaian (Achievements)";
        achHeader.AddThemeFontSizeOverride("font_size", 24);
        achHeader.AddThemeColorOverride("font_color", new Color(1f, 0.88f, 0.35f));

        achHeaderRow.AddChild(trophyRect);
        achHeaderRow.AddChild(achHeader);
        _itemsContainer.AddChild(achHeaderRow);

        foreach (var ach in AchievementManager.AllAchievements)
        {
            bool unlocked = AchievementManager.IsUnlocked(ach.Id);
            var achCard = new PanelContainer();
            achCard.AddThemeStyleboxOverride("panel", unlocked ? _achUnlockedStyle : _achLockedStyle);

            var achRow = new HBoxContainer();
            achRow.AddThemeConstantOverride("separation", 12);

            var statusIcon = new TextureRect
            {
                Texture = unlocked ? _checkIcon : _lockIcon,
                CustomMinimumSize = new Vector2(26, 26),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
            };

            var achLabel = new Label();
            achLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            achLabel.Text = unlocked
                ? $"{ach.Title} — {ach.Description} (+${ach.Reward})"
                : $"{ach.Title} — {ach.Description} (Hadiah: +${ach.Reward})";
            achLabel.AddThemeFontSizeOverride("font_size", 18);
            achLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            achLabel.Modulate = unlocked ? new Color(0.75f, 1f, 0.78f) : new Color(0.8f, 0.82f, 0.84f);

            achRow.AddChild(statusIcon);
            achRow.AddChild(achLabel);
            achCard.AddChild(achRow);
            _itemsContainer.AddChild(achCard);
        }

        if (!preserveFocus)
        {
            _closeButton?.CallDeferred(Control.MethodName.GrabFocus);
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
            GameManager.Instance.OnMoneyChanged -= OnMoneyChanged;
        }
    }
}
