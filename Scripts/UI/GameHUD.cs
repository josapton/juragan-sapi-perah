using Godot;

/// <summary>
/// GameHUD — menampilkan informasi game di layar dengan kontras tinggi (HUD pills, Order Cards,
/// Red-Dot badge pada tombol Toko, animasi Tween modal/toast/uang, dan focus management).
/// </summary>
public partial class GameHUD : CanvasLayer
{
    private const float OrderTimeoutDefault = 75f;

    private Control _moneyPill;
    private Label _moneyLabel;
    private Label _stageLabel;
    private VBoxContainer _ordersList;
    private Label _timerLabel;
    private Label _statusLabel;
    private Button _shopButton;
    private Control _shopBadge;
    private Label _shopBadgeLabel;
    private Control _hudRoot;
    private Control _gameOverOverlay;
    private PanelContainer _gameOverPanel;
    private Label _gameOverStatsLabel;
    private Button _restartButton;
    private Button _gameOverShopButton;
    private Control _pauseOverlay;
    private PanelContainer _pausePanel;
    private Button _resumeButton;
    private Button _pauseShopButton;
    private Button _pauseRestartButton;
    private Button _pauseMainMenuButton;
    private Control _toastPill;
    private Label _toastLabel;
    private float _toastTimer;
    private bool _toastFadingOut;
    private int _lastOrderSecond = -1;
    private int _lastTimerSecond = -1;
    private int _lastMoneyValue = -1;
    private OrderManager _orderManager;

    private StyleBoxFlat _orderCardStyle;
    private StyleBoxFlat _orderCardUrgentStyle;
    private StyleBoxFlat _barBgStyle;
    private StyleBoxFlat _barFillOkStyle;
    private StyleBoxFlat _barFillWarnStyle;
    private StyleBoxFlat _barFillUrgentStyle;

    public override void _Ready()
    {
        _hudRoot = FindChildByName<Control>("MarginContainer");
        _moneyPill = FindChildByName<Control>("MoneyPill");
        _moneyLabel = FindChildByName<Label>("MoneyLabel");
        _stageLabel = FindChildByName<Label>("StageLabel");
        _ordersList = FindChildByName<VBoxContainer>("OrdersList");
        _timerLabel = FindChildByName<Label>("TimerLabel");
        _statusLabel = FindChildByName<Label>("StatusLabel");
        _shopButton = FindChildByName<Button>("ShopButton");
        _shopBadge = FindChildByName<Control>("ShopBadge");
        _shopBadgeLabel = FindChildByName<Label>("ShopBadgeLabel");
        _gameOverOverlay = FindChildByName<Control>("GameOverOverlay");
        _gameOverPanel = _gameOverOverlay?.GetNodeOrNull<PanelContainer>("CenterContainer/PanelContainer");
        _gameOverStatsLabel = FindChildByName<Label>("GameOverStatsLabel");
        _restartButton = FindChildByName<Button>("RestartButton");
        _gameOverShopButton = FindChildByName<Button>("GameOverShopButton");
        _pauseOverlay = FindChildByName<Control>("PauseOverlay");
        _pausePanel = _pauseOverlay?.GetNodeOrNull<PanelContainer>("CenterContainer/PanelContainer");
        _resumeButton = FindChildByName<Button>("ResumeButton");
        _pauseShopButton = FindChildByName<Button>("PauseShopButton");
        _pauseRestartButton = FindChildByName<Button>("PauseRestartButton");
        _pauseMainMenuButton = FindChildByName<Button>("PauseMainMenuButton");
        _toastPill = FindChildByName<Control>("ToastPill");
        _toastLabel = FindChildByName<Label>("ToastLabel");

        InitOrderStyles();

        if (_toastPill != null) _toastPill.Visible = false;

        if (_shopButton != null) _shopButton.Pressed += () => GameManager.Instance?.ToggleShop();
        if (_restartButton != null) _restartButton.Pressed += () => GameManager.Instance?.RestartGame();
        if (_gameOverShopButton != null) _gameOverShopButton.Pressed += () => GameManager.Instance?.ToggleShop();
        if (_resumeButton != null) _resumeButton.Pressed += () => GameManager.Instance?.TogglePause();
        if (_pauseShopButton != null) _pauseShopButton.Pressed += () => GameManager.Instance?.ToggleShop();
        if (_pauseRestartButton != null) _pauseRestartButton.Pressed += () => GameManager.Instance?.RestartGame();
        if (_pauseMainMenuButton != null) _pauseMainMenuButton.Pressed += () => GameManager.Instance?.GoToMainMenu();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged += UpdateMoneyDisplay;
            GameManager.Instance.OnStateChanged += UpdateStatusDisplay;
            GameManager.Instance.OnStageChanged += UpdateStageDisplay;
            GameManager.Instance.OnNotification += ShowToast;
        }

        _orderManager = GetTree().Root.GetNodeOrNull<OrderManager>("GameScene/OrderManager");

        if (_orderManager != null)
        {
            _orderManager.OnOrderSpawned += UpdateOrdersDisplay;
            _orderManager.OnOrderCompleted += UpdateOrdersDisplay;
            _orderManager.OnOrderExpired += UpdateOrdersDisplay;
        }

        _lastMoneyValue = GameManager.Instance?.Money ?? 0;
        UpdateMoneyDisplay(_lastMoneyValue);
        UpdateStageDisplay(GameManager.Instance?.CurrentStage ?? 1);
        UpdateOrdersDisplay();
        UpdateStatusDisplay((int)(GameManager.Instance?.CurrentState ?? GameManager.GameState.WaitingToStart));
    }

    private void InitOrderStyles()
    {
        _orderCardStyle = MakeBox(new Color(0.11f, 0.14f, 0.13f, 0.92f), new Color(0.88f, 0.76f, 0.34f, 0.78f), 12, 14, 9);
        _orderCardUrgentStyle = MakeBox(new Color(0.28f, 0.11f, 0.1f, 0.95f), new Color(1f, 0.38f, 0.25f, 0.95f), 12, 14, 9);
        _barBgStyle = MakeBox(new Color(0.08f, 0.09f, 0.1f, 0.9f), new Color(0, 0, 0, 0), 4, 0, 0);
        _barFillOkStyle = MakeBox(new Color(0.25f, 0.82f, 0.38f, 1f), new Color(0, 0, 0, 0), 4, 0, 0);
        _barFillWarnStyle = MakeBox(new Color(0.96f, 0.7f, 0.2f, 1f), new Color(0, 0, 0, 0), 4, 0, 0);
        _barFillUrgentStyle = MakeBox(new Color(0.95f, 0.28f, 0.22f, 1f), new Color(0, 0, 0, 0), 4, 0, 0);
    }

    private static StyleBoxFlat MakeBox(Color bg, Color border, int radius, int padX, int padY)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = border.A > 0 ? 2 : 0,
            BorderWidthTop = border.A > 0 ? 2 : 0,
            BorderWidthRight = border.A > 0 ? 2 : 0,
            BorderWidthBottom = border.A > 0 ? 3 : 0,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomRight = radius,
            CornerRadiusBottomLeft = radius,
            ContentMarginLeft = padX,
            ContentMarginRight = padX,
            ContentMarginTop = padY,
            ContentMarginBottom = padY,
            ShadowColor = new Color(0f, 0f, 0f, 0.3f),
            ShadowSize = 4,
            ShadowOffset = new Vector2(0f, 2f)
        };
    }

    private void AnimateModalPop(Control overlay, PanelContainer panel)
    {
        if (overlay != null)
        {
            overlay.Modulate = new Color(1f, 1f, 1f, 0f);
            var bgTween = CreateTween();
            bgTween.TweenProperty(overlay, "modulate:a", 1f, 0.16f);
        }

        if (panel != null)
        {
            panel.PivotOffset = panel.Size * 0.5f;
            panel.Scale = new Vector2(0.9f, 0.9f);
            var panelTween = CreateTween();
            panelTween.TweenProperty(panel, "scale", Vector2.One, 0.24f)
                .SetTrans(Tween.TransitionType.Back)
                .SetEase(Tween.EaseType.Out);
        }
    }

    private void PunchControl(Control ctrl, float scalePeak = 1.12f)
    {
        if (ctrl == null) return;
        ctrl.PivotOffset = ctrl.Size * 0.5f;
        var tween = CreateTween();
        tween.TweenProperty(ctrl, "scale", new Vector2(scalePeak, scalePeak), 0.1f)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(ctrl, "scale", Vector2.One, 0.18f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
    }

    public override void _Process(double delta)
    {
        if (_toastTimer > 0f)
        {
            _toastTimer -= (float)delta;
            if (_toastTimer <= 0.35f && !_toastFadingOut && _toastPill != null)
            {
                _toastFadingOut = true;
                var fade = CreateTween();
                fade.TweenProperty(_toastPill, "modulate:a", 0f, 0.3f);
            }
            if (_toastTimer <= 0f && _toastPill != null)
            {
                _toastPill.Visible = false;
                _toastFadingOut = false;
            }
        }

        if (GameManager.Instance == null) return;

        if (GameManager.Instance.IsGamePlaying())
        {
            float timeLeft = Mathf.Max(0f, GameManager.Instance.GetGamePlayingTimerRemaining());
            int secInt = Mathf.CeilToInt(timeLeft);

            if (secInt != _lastTimerSecond)
            {
                _lastTimerSecond = secInt;
                if (_timerLabel != null)
                {
                    int minutes = secInt / 60;
                    int seconds = secInt % 60;
                    bool urgent = secInt <= 30 && secInt > 0;
                    _timerLabel.Text = $"{minutes:00}:{seconds:00}";
                    _timerLabel.AddThemeColorOverride("font_color",
                        urgent ? new Color(1f, 0.38f, 0.28f) : new Color(0.99f, 0.98f, 0.94f));
                }
            }

            if (secInt != _lastOrderSecond)
            {
                _lastOrderSecond = secInt;
                UpdateOrdersDisplay();
            }
        }
        else if (GameManager.Instance.CurrentState == GameManager.GameState.CountdownToStart)
        {
            float countdown = GameManager.Instance.GetCountdownTimer();
            if (_statusLabel != null)
            {
                _statusLabel.Text = $"🚦 Mulai dalam {Mathf.CeilToInt(countdown)}...";
            }
        }
    }

    private void UpdateMoneyDisplay(int amount)
    {
        if (_moneyLabel != null)
        {
            _moneyLabel.Text = $"${amount}";
        }

        if (amount > _lastMoneyValue && _moneyPill != null)
        {
            PunchControl(_moneyPill, 1.12f);
        }
        _lastMoneyValue = amount;

        UpdateShopBadge(amount);
    }

    /// <summary>
    /// Red-dot circular badge (ala LGUI) pada tombol Toko saat ada upgrade/mesin yang mampu dibeli.
    /// </summary>
    private void UpdateShopBadge(int currentMoney)
    {
        if (_shopButton == null) return;

        int affordableCount = 0;
        Node stationsNode = GetTree().Root.GetNodeOrNull("GameScene/Stations");
        if (stationsNode != null)
        {
            foreach (Node child in stationsNode.GetChildren())
            {
                if (child is IUpgradeable u && !u.IsMaxLevel() && currentMoney >= u.GetUpgradeCost())
                {
                    affordableCount++;
                }
            }
        }

        if (Player.Instance is IUpgradeable p && !p.IsMaxLevel() && currentMoney >= p.GetUpgradeCost())
        {
            affordableCount++;
        }

        if (_shopBadge != null && _shopBadgeLabel != null)
        {
            _shopBadge.Visible = affordableCount > 0;
            _shopBadgeLabel.Text = affordableCount.ToString();
            if (affordableCount > 0)
            {
                PunchControl(_shopBadge, 1.2f);
            }
        }

        _shopButton.AddThemeColorOverride("font_color",
            affordableCount > 0 ? new Color(1f, 0.94f, 0.55f) : new Color(1f, 0.99f, 0.95f));
    }

    private void UpdateStageDisplay(int stage)
    {
        if (_stageLabel != null)
        {
            string stageName = GameManager.Instance?.GetStageName() ?? "Peternak Pemula";
            _stageLabel.Text = $"Tahap {stage}: {stageName}";
        }
    }

    private void UpdateOrdersDisplay()
    {
        if (_ordersList == null || _orderManager == null) return;

        foreach (Node child in _ordersList.GetChildren())
        {
            child.QueueFree();
        }

        if (_orderManager.WaitingOrders.Count == 0)
        {
            var emptyCard = new PanelContainer();
            emptyCard.AddThemeStyleboxOverride("panel", _orderCardStyle);
            var emptyLabel = new Label();
            emptyLabel.Text = "📋 Menunggu pesanan...";
            emptyLabel.AddThemeFontSizeOverride("font_size", 18);
            emptyCard.AddChild(emptyLabel);
            _ordersList.AddChild(emptyCard);
            return;
        }

        foreach (var order in _orderManager.WaitingOrders)
        {
            float ratio = Mathf.Clamp(order.TimeRemaining / OrderTimeoutDefault, 0f, 1f);
            bool urgent = ratio < 0.25f;
            bool warn = !urgent && ratio < 0.5f;

            var card = new PanelContainer();
            card.CustomMinimumSize = new Vector2(300, 0);
            card.AddThemeStyleboxOverride("panel", urgent ? _orderCardUrgentStyle : _orderCardStyle);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 6);

            var header = new HBoxContainer();
            header.AddThemeConstantOverride("separation", 10);

            var nameLabel = new Label();
            nameLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            nameLabel.Text = urgent ? $"⚠️ {order.Recipe.RecipeName}" : order.Recipe.RecipeName;
            nameLabel.AddThemeFontSizeOverride("font_size", 18);

            var rewardLabel = new Label();
            rewardLabel.Text = $"${order.Recipe.RewardMoney}";
            rewardLabel.AddThemeFontSizeOverride("font_size", 18);
            rewardLabel.AddThemeColorOverride("font_color", new Color(0.65f, 0.98f, 0.72f));

            header.AddChild(nameLabel);
            header.AddChild(rewardLabel);

            var timeRow = new HBoxContainer();
            timeRow.AddThemeConstantOverride("separation", 8);

            var bar = new ProgressBar();
            bar.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bar.CustomMinimumSize = new Vector2(0, 10);
            bar.ShowPercentage = false;
            bar.MinValue = 0;
            bar.MaxValue = 1;
            bar.Value = ratio;
            bar.AddThemeStyleboxOverride("background", _barBgStyle);
            bar.AddThemeStyleboxOverride("fill",
                urgent ? _barFillUrgentStyle : (warn ? _barFillWarnStyle : _barFillOkStyle));

            var secLabel = new Label();
            secLabel.Text = $"{Mathf.Max(0, Mathf.CeilToInt(order.TimeRemaining))}s";
            secLabel.AddThemeFontSizeOverride("font_size", 18);
            secLabel.CustomMinimumSize = new Vector2(46, 0);
            secLabel.HorizontalAlignment = HorizontalAlignment.Right;

            timeRow.AddChild(bar);
            timeRow.AddChild(secLabel);

            vbox.AddChild(header);
            vbox.AddChild(timeRow);
            card.AddChild(vbox);
            _ordersList.AddChild(card);
        }
    }

    private void UpdateStatusDisplay(int newState)
    {
        if (_statusLabel == null) return;

        GameManager.GameState state = (GameManager.GameState)newState;
        bool modalOpen = state == GameManager.GameState.Paused
            || state == GameManager.GameState.GameOver
            || state == GameManager.GameState.Shopping;

        if (_hudRoot != null)
        {
            _hudRoot.MouseBehaviorRecursive = modalOpen
                ? Control.MouseBehaviorRecursiveEnum.Disabled
                : Control.MouseBehaviorRecursiveEnum.Enabled;
            _hudRoot.FocusBehaviorRecursive = modalOpen
                ? Control.FocusBehaviorRecursiveEnum.Disabled
                : Control.FocusBehaviorRecursiveEnum.Enabled;
        }

        if (_pauseOverlay != null)
        {
            bool wasVisible = _pauseOverlay.Visible;
            _pauseOverlay.Visible = state == GameManager.GameState.Paused;
            if (_pauseOverlay.Visible && !wasVisible)
            {
                AnimateModalPop(_pauseOverlay, _pausePanel);
                _resumeButton?.CallDeferred(Control.MethodName.GrabFocus);
            }
        }

        if (_gameOverOverlay != null)
        {
            bool wasVisible = _gameOverOverlay.Visible;
            _gameOverOverlay.Visible = state == GameManager.GameState.GameOver;
            if (_gameOverOverlay.Visible && _gameOverStatsLabel != null && GameManager.Instance != null)
            {
                _gameOverStatsLabel.Text =
                    $"📦 Pengiriman Berhasil: {GameManager.Instance.SuccessfulDeliveries}\n" +
                    $"💰 Uang Saat Ini: ${GameManager.Instance.Money}\n" +
                    $"🏆 Tahap {GameManager.Instance.CurrentStage}: {GameManager.Instance.GetStageName()}";
                if (!wasVisible)
                {
                    AnimateModalPop(_gameOverOverlay, _gameOverPanel);
                }
                _restartButton?.CallDeferred(Control.MethodName.GrabFocus);
            }
        }

        if (!modalOpen && GameManager.Instance != null)
        {
            UpdateShopBadge(GameManager.Instance.Money);
        }

        _statusLabel.Text = state switch
        {
            GameManager.GameState.WaitingToStart => "Tekan [E] untuk mulai!  •  [B] Toko Upgrade  •  [F] Rawat / Ganti Mode",
            GameManager.GameState.CountdownToStart => $"🚦 Mulai dalam {Mathf.CeilToInt(GameManager.Instance.GetCountdownTimer())}...",
            GameManager.GameState.GamePlaying => "[WASD] Gerak  •  [E] Interact  •  [F] Rawat / Mode  •  [B] Toko  •  [Esc] Pause",
            GameManager.GameState.Paused => "⏸️ Game Dijeda — Tekan [Esc] untuk lanjut",
            GameManager.GameState.Shopping => "🛒 Toko Upgrade — Tekan [B] untuk kembali",
            GameManager.GameState.GameOver => "⏰ Ronde Selesai — Tekan [R] untuk ronde baru",
            _ => ""
        };
    }

    private void ShowToast(string message)
    {
        if (_toastLabel == null || _toastPill == null) return;
        _toastLabel.Text = message;
        _toastPill.Visible = true;
        _toastFadingOut = false;
        _toastTimer = 2.8f;

        _toastPill.Modulate = new Color(1f, 1f, 1f, 0f);
        _toastPill.PivotOffset = _toastPill.Size * 0.5f;
        _toastPill.Scale = new Vector2(0.88f, 0.88f);
        var tween = CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(_toastPill, "modulate:a", 1f, 0.16f);
        tween.TweenProperty(_toastPill, "scale", Vector2.One, 0.2f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
    }

    private T FindChildByName<T>(string name) where T : Node
    {
        return FindChild(name, true, false) as T;
    }

    public override void _ExitTree()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged -= UpdateMoneyDisplay;
            GameManager.Instance.OnStateChanged -= UpdateStatusDisplay;
            GameManager.Instance.OnStageChanged -= UpdateStageDisplay;
            GameManager.Instance.OnNotification -= ShowToast;
        }

        if (_orderManager != null)
        {
            _orderManager.OnOrderSpawned -= UpdateOrdersDisplay;
            _orderManager.OnOrderCompleted -= UpdateOrdersDisplay;
            _orderManager.OnOrderExpired -= UpdateOrdersDisplay;
        }
    }
}
