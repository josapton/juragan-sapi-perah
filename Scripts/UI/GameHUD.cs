using Godot;

/// <summary>
/// GameHUD — menampilkan informasi game di layar (uang, pesanan, timer).
/// CanvasLayer agar selalu di atas 3D scene.
/// Mencari Label nodes otomatis berdasarkan nama.
/// </summary>
public partial class GameHUD : CanvasLayer
{
    // ========== PRIVATE ==========
    private Label _moneyLabel;
    private Label _ordersLabel;
    private Label _timerLabel;
    private Label _statusLabel;
    private OrderManager _orderManager;

    public override void _Ready()
    {
        // Cari Label nodes berdasarkan nama
        _moneyLabel = FindChildByName<Label>("MoneyLabel");
        _ordersLabel = FindChildByName<Label>("OrdersLabel");
        _timerLabel = FindChildByName<Label>("TimerLabel");
        _statusLabel = FindChildByName<Label>("StatusLabel");

        // Connect ke GameManager signals
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged += UpdateMoneyDisplay;
            GameManager.Instance.OnStateChanged += UpdateStatusDisplay;
        }

        // Cari OrderManager
        _orderManager = GetTree().Root.GetNodeOrNull<OrderManager>("GameScene/OrderManager");

        if (_orderManager != null)
        {
            _orderManager.OnOrderSpawned += UpdateOrdersDisplay;
            _orderManager.OnOrderCompleted += UpdateOrdersDisplay;
            _orderManager.OnOrderExpired += UpdateOrdersDisplay;
        }

        // Initial display
        UpdateMoneyDisplay(GameManager.Instance?.Money ?? 0);
        UpdateOrdersDisplay();
        UpdateStatusDisplay((int)(GameManager.Instance?.CurrentState ?? GameManager.GameState.WaitingToStart));
    }

    public override void _Process(double delta)
    {
        // Update timer
        if (GameManager.Instance != null && GameManager.Instance.IsGamePlaying())
        {
            float normalized = GameManager.Instance.GetGamePlayingTimerNormalized();
            float timeLeft = normalized * 120f;
            if (_timerLabel != null)
            {
                int minutes = (int)(timeLeft / 60f);
                int seconds = (int)(timeLeft % 60f);
                _timerLabel.Text = $"⏱ {minutes:00}:{seconds:00}";
            }
        }

        // Update countdown display
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState == GameManager.GameState.CountdownToStart)
        {
            float countdown = GameManager.Instance.GetCountdownTimer();
            if (_statusLabel != null)
            {
                _statusLabel.Text = $"Mulai dalam {Mathf.CeilToInt(countdown)}...";
            }
        }

        // Update orders with remaining time
        if (_orderManager != null && GameManager.Instance != null && GameManager.Instance.IsGamePlaying())
        {
            UpdateOrdersDisplay();
        }
    }

    private void UpdateMoneyDisplay(int amount)
    {
        if (_moneyLabel != null)
        {
            _moneyLabel.Text = $"💰 ${amount}";
        }
    }

    private void UpdateOrdersDisplay()
    {
        if (_ordersLabel == null || _orderManager == null) return;

        if (_orderManager.WaitingOrders.Count == 0)
        {
            _ordersLabel.Text = "📋 Pesanan: (kosong)";
            return;
        }

        string orderText = "📋 Pesanan:\n";
        foreach (var order in _orderManager.WaitingOrders)
        {
            string timeStr = order.TimeRemaining > 0
                ? $" ({order.TimeRemaining:0}s)"
                : "";
            orderText += $"  • {order.Recipe.RecipeName} - ${order.Recipe.RewardMoney}{timeStr}\n";
        }
        _ordersLabel.Text = orderText.TrimEnd('\n');
    }

    private void UpdateStatusDisplay(int newState)
    {
        if (_statusLabel == null) return;

        GameManager.GameState state = (GameManager.GameState)newState;
        _statusLabel.Text = state switch
        {
            GameManager.GameState.WaitingToStart => "Tekan E untuk mulai!",
            GameManager.GameState.CountdownToStart =>
                $"Mulai dalam {GameManager.Instance.GetCountdownTimer():0}...",
            GameManager.GameState.GamePlaying => "",
            GameManager.GameState.GameOver =>
                $"SELESAI! Pengiriman: {GameManager.Instance.SuccessfulDeliveries} | Uang: ${GameManager.Instance.Money}",
            _ => ""
        };
    }

    /// <summary>Helper: cari child node berdasarkan nama secara rekursif.</summary>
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
        }

        if (_orderManager != null)
        {
            _orderManager.OnOrderSpawned -= UpdateOrdersDisplay;
            _orderManager.OnOrderCompleted -= UpdateOrdersDisplay;
            _orderManager.OnOrderExpired -= UpdateOrdersDisplay;
        }
    }
}
