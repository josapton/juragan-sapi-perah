using Godot;

/// <summary>
/// GameHUD — menampilkan informasi game di layar (uang, tahap, pesanan, timer, tombol toko).
/// CanvasLayer agar selalu di atas 3D scene.
/// </summary>
public partial class GameHUD : CanvasLayer
{
    private Label _moneyLabel;
    private Label _stageLabel;
    private Label _ordersLabel;
    private Label _timerLabel;
    private Label _statusLabel;
    private Button _shopButton;
    private Control _gameOverOverlay;
    private Label _gameOverStatsLabel;
    private Button _restartButton;
    private Button _gameOverShopButton;
    private Control _pauseOverlay;
    private Button _resumeButton;
    private Button _pauseShopButton;
    private Button _pauseRestartButton;
    private Button _pauseMainMenuButton;
    private Label _toastLabel;
    private float _toastTimer;
    private OrderManager _orderManager;

    public override void _Ready()
    {
        _moneyLabel = FindChildByName<Label>("MoneyLabel");
        _stageLabel = FindChildByName<Label>("StageLabel");
        _ordersLabel = FindChildByName<Label>("OrdersLabel");
        _timerLabel = FindChildByName<Label>("TimerLabel");
        _statusLabel = FindChildByName<Label>("StatusLabel");
        _shopButton = FindChildByName<Button>("ShopButton");
        _gameOverOverlay = FindChildByName<Control>("GameOverOverlay");
        _gameOverStatsLabel = FindChildByName<Label>("GameOverStatsLabel");
        _restartButton = FindChildByName<Button>("RestartButton");
        _gameOverShopButton = FindChildByName<Button>("GameOverShopButton");
        _pauseOverlay = FindChildByName<Control>("PauseOverlay");
        _resumeButton = FindChildByName<Button>("ResumeButton");
        _pauseShopButton = FindChildByName<Button>("PauseShopButton");
        _pauseRestartButton = FindChildByName<Button>("PauseRestartButton");
        _pauseMainMenuButton = FindChildByName<Button>("PauseMainMenuButton");
        _toastLabel = FindChildByName<Label>("ToastLabel");

        if (_toastLabel != null) _toastLabel.Visible = false;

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

        UpdateMoneyDisplay(GameManager.Instance?.Money ?? 0);
        UpdateStageDisplay(GameManager.Instance?.CurrentStage ?? 1);
        UpdateOrdersDisplay();
        UpdateStatusDisplay((int)(GameManager.Instance?.CurrentState ?? GameManager.GameState.WaitingToStart));
    }

    public override void _Process(double delta)
    {
        if (_toastTimer > 0f)
        {
            _toastTimer -= (float)delta;
            if (_toastTimer <= 0f && _toastLabel != null)
            {
                _toastLabel.Visible = false;
            }
        }

        if (GameManager.Instance == null) return;

        if (GameManager.Instance.IsGamePlaying())
        {
            float timeLeft = Mathf.Max(0f, GameManager.Instance.GetGamePlayingTimerRemaining());
            if (_timerLabel != null)
            {
                int minutes = (int)(timeLeft / 60f);
                int seconds = (int)(timeLeft % 60f);
                _timerLabel.Text = $"⏱ {minutes:00}:{seconds:00}";
            }
            UpdateOrdersDisplay();
        }
        else if (GameManager.Instance.CurrentState == GameManager.GameState.CountdownToStart)
        {
            float countdown = GameManager.Instance.GetCountdownTimer();
            if (_statusLabel != null)
            {
                _statusLabel.Text = $"Mulai dalam {Mathf.CeilToInt(countdown)}...";
            }
        }
    }

    private void UpdateMoneyDisplay(int amount)
    {
        if (_moneyLabel != null)
        {
            _moneyLabel.Text = $"💰 ${amount}";
        }
    }

    private void UpdateStageDisplay(int stage)
    {
        if (_stageLabel != null)
        {
            string stageName = GameManager.Instance?.GetStageName() ?? "Peternak Pemula";
            _stageLabel.Text = $"🏆 Tahap {stage}: {stageName}";
        }
    }

    private void UpdateOrdersDisplay()
    {
        if (_ordersLabel == null || _orderManager == null) return;

        if (_orderManager.WaitingOrders.Count == 0)
        {
            _ordersLabel.Text = "📋 Pesanan: (menunggu...)";
            return;
        }

        string orderText = "📋 Pesanan Aktif:\n";
        foreach (var order in _orderManager.WaitingOrders)
        {
            string timeStr = order.TimeRemaining > 0 ? $" ({order.TimeRemaining:0}s)" : "";
            orderText += $"  • {order.Recipe.RecipeName} - ${order.Recipe.RewardMoney}{timeStr}\n";
        }
        _ordersLabel.Text = orderText.TrimEnd('\n');
    }

    private void UpdateStatusDisplay(int newState)
    {
        if (_statusLabel == null) return;

        GameManager.GameState state = (GameManager.GameState)newState;

        if (_pauseOverlay != null)
        {
            _pauseOverlay.Visible = state == GameManager.GameState.Paused;
        }

        if (_gameOverOverlay != null)
        {
            _gameOverOverlay.Visible = state == GameManager.GameState.GameOver;
            if (state == GameManager.GameState.GameOver && _gameOverStatsLabel != null && GameManager.Instance != null)
            {
                _gameOverStatsLabel.Text =
                    $"📦 Pengiriman Berhasil: {GameManager.Instance.SuccessfulDeliveries}\n" +
                    $"💰 Uang Saat Ini: ${GameManager.Instance.Money}\n" +
                    $"🏆 Tahap {GameManager.Instance.CurrentStage}: {GameManager.Instance.GetStageName()}";
            }
        }

        _statusLabel.Text = state switch
        {
            GameManager.GameState.WaitingToStart => "Tekan E untuk mulai! | [B] Toko Upgrade | [F] Ganti Mode Fermentasi",
            GameManager.GameState.CountdownToStart => $"Mulai dalam {Mathf.CeilToInt(GameManager.Instance.GetCountdownTimer())}...",
            GameManager.GameState.GamePlaying => "[WASD] Gerak | [E] Interact | [F] Ganti Resep | [B] Toko | [Esc] Pause",
            GameManager.GameState.Paused => "GAME DIJEDA (Tekan Esc untuk lanjut)",
            GameManager.GameState.Shopping => "TOKO UPGRADE (Tekan B untuk kembali)",
            GameManager.GameState.GameOver => "Ronde Selesai! Tekan R untuk Main Ronde Baru",
            _ => ""
        };
    }

    private void ShowToast(string message)
    {
        if (_toastLabel == null) return;
        _toastLabel.Text = message;
        _toastLabel.Visible = true;
        _toastTimer = 2.8f;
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
