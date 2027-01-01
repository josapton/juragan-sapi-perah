using Godot;

/// <summary>
/// GameManager — Autoload singleton yang mengelola state game, uang, dan progression tahap.
/// Mirip dengan KitchenGameManager di Kitchen Chaos (Unity).
/// Di-register sebagai Autoload di project.godot.
/// </summary>
public partial class GameManager : Node
{
    /// <summary>Singleton instance — akses dari mana saja via GameManager.Instance.</summary>
    public static GameManager Instance { get; private set; }

    // ========== SIGNALS ==========
    [Signal] public delegate void OnStateChangedEventHandler(int newState);
    [Signal] public delegate void OnMoneyChangedEventHandler(int newAmount);
    [Signal] public delegate void OnStageChangedEventHandler(int newStage);
    [Signal] public delegate void OnNotificationEventHandler(string message);

    // ========== GAME STATES ==========
    public enum GameState
    {
        WaitingToStart,     // Menunggu pemain memulai
        CountdownToStart,   // Hitung mundur 3-2-1
        GamePlaying,        // Game berjalan
        Paused,             // Game dijeda (Esc)
        GameOver,           // Waktu habis
        Shopping            // Di menu toko (beli/upgrade)
    }

    // ========== PROPERTIES ==========
    private GameState _currentState = GameState.WaitingToStart;
    private GameState _stateBeforeShop = GameState.GamePlaying;
    private GameState _stateBeforePause = GameState.GamePlaying;
    public GameState CurrentState => _currentState;

    private float _countdownTimer = 3f;
    private float _gamePlayingTimer;
    private float _gamePlayingTimerMax = 180f; // 3 menit per round

    private int _money = 0;
    public int Money => _money;

    private int _totalEarnings = 0;
    public int TotalEarnings => _totalEarnings;

    private int _currentStage = 1;
    public int CurrentStage => _currentStage;

    private int _successfulDeliveries = 0;
    public int SuccessfulDeliveries => _successfulDeliveries;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        if (Instance != null && GodotObject.IsInstanceValid(Instance) && Instance != this)
        {
            QueueFree();
            return;
        }
        Instance = this;

        // Buat SoundManager jika belum ada
        if (SoundManager.Instance == null || !GodotObject.IsInstanceValid(SoundManager.Instance))
        {
            var soundMgr = new SoundManager();
            soundMgr.Name = "SoundManager";
            AddChild(soundMgr);
        }

        CallDeferred(MethodName.LoadSavedProgress);
        GD.Print("[GameManager] Juragan Sapi Perah - Game Initialized!");
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void LoadSavedProgress()
    {
        var data = SaveManager.LoadGame();
        if (data == null) return;

        _money = data.Money;
        _totalEarnings = data.TotalEarnings;
        _currentStage = Mathf.Clamp(data.CurrentStage, 1, 5);
        _successfulDeliveries = data.SuccessfulDeliveries;
        AchievementManager.LoadUnlocked(data.UnlockedAchievements);

        if (Player.Instance != null)
        {
            Player.Instance.SetUpgradeLevel(data.PlayerSpeedLevel);
        }

        Node stationsNode = GetTree().Root.GetNodeOrNull("GameScene/Stations");
        if (stationsNode != null)
        {
            foreach (Node child in stationsNode.GetChildren())
            {
                if (data.UnlockedStations != null && data.UnlockedStations.Contains(child.Name))
                {
                    if (child is StasiunPemrosesan sp) sp.UnlockStation();
                    else if (child is Kulkas kulkas) kulkas.UnlockStation();
                }
                if (child is IUpgradeable upgradeable && data.StationLevels.TryGetValue(child.Name, out int lvl))
                {
                    upgradeable.SetUpgradeLevel(lvl);
                }
            }
        }

        EmitSignal(SignalName.OnMoneyChanged, _money);
        EmitSignal(SignalName.OnStageChanged, _currentStage);
        GD.Print($"[GameManager] Progress dimuat! (${_money}, Tahap {_currentStage})");
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("interact") && _currentState == GameState.WaitingToStart)
        {
            StartGame();
        }
        else if (@event.IsActionPressed("pause"))
        {
            if (_currentState == GameState.Shopping)
            {
                ToggleShop();
            }
            else
            {
                TogglePause();
            }
        }
        else if (@event.IsActionPressed("open_shop"))
        {
            ToggleShop();
        }
        else if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
        {
            if (keyEvent.Keycode == Key.R && _currentState == GameState.GameOver)
            {
                RestartGame();
            }
        }
    }

    public override void _Process(double delta)
    {
        switch (_currentState)
        {
            case GameState.WaitingToStart:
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
                    SaveManager.SaveGame(GetTree());
                    ChangeState(GameState.GameOver);
                }
                break;

            case GameState.Paused:
            case GameState.GameOver:
            case GameState.Shopping:
                break;
        }
    }

    // ========== PUBLIC METHODS ==========

    public void StartGame()
    {
        if (_currentState == GameState.WaitingToStart)
        {
            ChangeState(GameState.CountdownToStart);
            _countdownTimer = 3f;
        }
    }

    public void TogglePause()
    {
        if (_currentState == GameState.GamePlaying
            || _currentState == GameState.WaitingToStart
            || _currentState == GameState.CountdownToStart)
        {
            _stateBeforePause = _currentState;
            ChangeState(GameState.Paused);
        }
        else if (_currentState == GameState.Paused)
        {
            ChangeState(_stateBeforePause);
        }
    }

    public void ShowNotification(string message)
    {
        EmitSignal(SignalName.OnNotification, message);
    }

    public void ToggleShop()
    {
        if (_currentState == GameState.GamePlaying
            || _currentState == GameState.WaitingToStart
            || _currentState == GameState.GameOver
            || _currentState == GameState.Paused)
        {
            _stateBeforeShop = _currentState;
            ChangeState(GameState.Shopping);
        }
        else if (_currentState == GameState.Shopping)
        {
            ChangeState(_stateBeforeShop);
        }
    }

    public void RestartGame()
    {
        // Pertahankan uang, tahap, dan upgrade saat mulai ronde baru!
        SaveManager.SaveGame(GetTree());
        _gamePlayingTimer = _gamePlayingTimerMax;
        GetTree().ReloadCurrentScene();
        ChangeState(GameState.WaitingToStart);
    }

    public void GoToMainMenu()
    {
        SaveManager.SaveGame(GetTree());
        _gamePlayingTimer = _gamePlayingTimerMax;
        ChangeState(GameState.WaitingToStart);
        GetTree().ChangeSceneToFile("res://Scenes/Main/MainMenu.tscn");
    }

    public void ResetProgress()
    {
        SaveManager.DeleteSave();
        AchievementManager.Reset();
        _money = 0;
        _totalEarnings = 0;
        _currentStage = 1;
        _successfulDeliveries = 0;
        _gamePlayingTimer = _gamePlayingTimerMax;
        EmitSignal(SignalName.OnMoneyChanged, _money);
        EmitSignal(SignalName.OnStageChanged, _currentStage);
        GetTree().ReloadCurrentScene();
        ChangeState(GameState.WaitingToStart);
    }

    /// <summary>Tambah uang dari penjualan produk dairy.</summary>
    public void AddMoney(int amount)
    {
        _money += amount;
        _totalEarnings += amount;
        EmitSignal(SignalName.OnMoneyChanged, _money);
        UpdateStage();
        SaveManager.SaveGame(GetTree());
        GD.Print($"[GameManager] +${amount}! Total: ${_money} (Earnings: ${_totalEarnings})");
    }

    /// <summary>Kurangi uang (untuk beli/upgrade). Return false jika uang tidak cukup.</summary>
    public bool SpendMoney(int amount)
    {
        if (_money >= amount)
        {
            _money -= amount;
            EmitSignal(SignalName.OnMoneyChanged, _money);
            SaveManager.SaveGame(GetTree());
            GD.Print($"[GameManager] -${amount} spent. Remaining: ${_money}");
            return true;
        }
        GD.Print($"[GameManager] Uang tidak cukup! Need ${amount}, have ${_money}");
        return false;
    }

    public void DeliverySuccess()
    {
        _successfulDeliveries++;
        AchievementManager.TryUnlock("first_delivery");
        if (_successfulDeliveries >= 10)
        {
            AchievementManager.TryUnlock("deliveries_10");
        }
    }

    public bool IsGamePlaying() => _currentState == GameState.GamePlaying;

    public float GetGamePlayingTimerRemaining() => _gamePlayingTimer;

    public float GetGamePlayingTimerNormalized() => _gamePlayingTimer / _gamePlayingTimerMax;

    public float GetCountdownTimer() => _countdownTimer;

    public string GetStageName() => _currentStage switch
    {
        1 => "Peternak Pemula",
        2 => "Peternak Berkembang",
        3 => "Peternak Maju",
        4 => "Juragan Sapi",
        5 => "Raja Dairy",
        _ => "Peternak"
    };

    // ========== PRIVATE ==========

    private void UpdateStage()
    {
        int newStage = _totalEarnings switch
        {
            >= 1500 => 5,
            >= 700 => 4,
            >= 300 => 3,
            >= 100 => 2,
            _ => 1
        };

        if (newStage != _currentStage)
        {
            _currentStage = newStage;
            EmitSignal(SignalName.OnStageChanged, _currentStage);
            ShowNotification($"NAIK TAHAP {newStage}: {GetStageName()}!");
            if (newStage >= 5)
            {
                AchievementManager.TryUnlock("stage_5");
            }
            GD.Print($"[GameManager] 🏆 Naik Tahap {newStage}: {GetStageName()}!");
        }
    }

    private void ChangeState(GameState newState)
    {
        _currentState = newState;
        EmitSignal(SignalName.OnStateChanged, (int)newState);
        GD.Print($"[GameManager] State changed to: {newState}");
    }
}
