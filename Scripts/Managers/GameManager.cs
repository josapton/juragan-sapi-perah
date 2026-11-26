using Godot;

/// <summary>
/// GameManager — Autoload singleton yang mengelola state game.
/// Mirip dengan KitchenGameManager di Kitchen Chaos (Unity).
/// Di-register sebagai Autoload di project.godot.
/// </summary>
public partial class GameManager : Node
{
    /// <summary>Singleton instance — akses dari mana saja via GameManager.Instance.</summary>
    public static GameManager Instance { get; private set; }

    // ========== SIGNALS (mirip C# Events di Unity) ==========
    [Signal] public delegate void OnStateChangedEventHandler(int newState);
    [Signal] public delegate void OnMoneyChangedEventHandler(int newAmount);

    // ========== GAME STATES ==========
    public enum GameState
    {
        WaitingToStart,     // Menunggu pemain memulai
        CountdownToStart,   // Hitung mundur 3-2-1
        GamePlaying,        // Game berjalan
        GameOver,           // Waktu habis
        Shopping            // Di menu toko (beli/upgrade)
    }

    // ========== PROPERTIES ==========
    private GameState _currentState = GameState.WaitingToStart;
    public GameState CurrentState => _currentState;

    private float _countdownTimer = 3f;
    private float _gamePlayingTimer;
    private float _gamePlayingTimerMax = 120f; // 2 menit per round awal

    private int _money = 0;
    public int Money => _money;

    private int _successfulDeliveries = 0;
    public int SuccessfulDeliveries => _successfulDeliveries;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        Instance = this;
        GD.Print("[GameManager] Juragan Sapi Perah - Game Initialized!");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("interact") && _currentState == GameState.WaitingToStart)
        {
            StartGame();
        }
    }

    public override void _Process(double delta)
    {
        switch (_currentState)
        {
            case GameState.WaitingToStart:
                // Menunggu player tekan E untuk mulai
                break;

            case GameState.CountdownToStart:
                _countdownTimer -= (float)delta;
                if (_countdownTimer <= 0f)
                {
                    ChangeState(GameState.GamePlaying);
                    _gamePlayingTimer = _gamePlayingTimerMax;
                }
                break;

            case GameState.GamePlaying:
                _gamePlayingTimer -= (float)delta;
                if (_gamePlayingTimer <= 0f)
                {
                    ChangeState(GameState.GameOver);
                }
                break;

            case GameState.GameOver:
                // Menunggu restart
                break;

            case GameState.Shopping:
                // Handled by ShopUI
                break;
        }
    }

    // ========== PUBLIC METHODS ==========

    /// <summary>Mulai game (dari WaitingToStart ke Countdown).</summary>
    public void StartGame()
    {
        if (_currentState == GameState.WaitingToStart)
        {
            ChangeState(GameState.CountdownToStart);
            _countdownTimer = 3f;
        }
    }

    /// <summary>Tambah uang dari penjualan produk dairy.</summary>
    public void AddMoney(int amount)
    {
        _money += amount;
        EmitSignal(SignalName.OnMoneyChanged, _money);
        GD.Print($"[GameManager] +${amount}! Total: ${_money}");
    }

    /// <summary>Kurangi uang (untuk beli/upgrade). Return false jika uang tidak cukup.</summary>
    public bool SpendMoney(int amount)
    {
        if (_money >= amount)
        {
            _money -= amount;
            EmitSignal(SignalName.OnMoneyChanged, _money);
            GD.Print($"[GameManager] -${amount} spent. Remaining: ${_money}");
            return true;
        }
        GD.Print($"[GameManager] Uang tidak cukup! Need ${amount}, have ${_money}");
        return false;
    }

    /// <summary>Catat pengiriman berhasil.</summary>
    public void DeliverySuccess()
    {
        _successfulDeliveries++;
    }

    /// <summary>Apakah game sedang berjalan?</summary>
    public bool IsGamePlaying()
    {
        return _currentState == GameState.GamePlaying;
    }

    /// <summary>Sisa waktu game dalam detik.</summary>
    public float GetGamePlayingTimerNormalized()
    {
        return _gamePlayingTimer / _gamePlayingTimerMax;
    }

    /// <summary>Sisa waktu countdown.</summary>
    public float GetCountdownTimer()
    {
        return _countdownTimer;
    }

    // ========== PRIVATE ==========

    private void ChangeState(GameState newState)
    {
        _currentState = newState;
        EmitSignal(SignalName.OnStateChanged, (int)newState);
        GD.Print($"[GameManager] State changed to: {newState}");
    }
}
