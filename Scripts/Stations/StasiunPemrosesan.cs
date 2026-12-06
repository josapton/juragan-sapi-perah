using Godot;

/// <summary>
/// StasiunPemrosesan — station generik yang memproses DairyObject dengan state machine.
/// Mirip dengan StoveCounter di Kitchen Chaos (Unity).
/// Mendukung Upgrade Lv 1 → 3 (kecepatan naik, Lv 3 = auto-stop tanpa gosong).
/// </summary>
public partial class StasiunPemrosesan : BaseStation, IUpgradeable
{
    // ========== ENUMS ==========
    public enum State { Idle, Processing, Done, Burned }

    // ========== SIGNALS ==========
    [Signal] public delegate void OnStateChangedEventHandler(int newState);
    [Signal] public delegate void OnProgressChangedEventHandler(float progressNormalized);

    // ========== EXPORTS ==========
    [ExportGroup("Processing Recipes")]
    [Export] private ProcessingRecipeSO[] _processingRecipes;

    [ExportGroup("Burn Settings")]
    [Export] private bool _canBurn = true;
    [Export] private DairyObjectSO _burnedOutputSO;
    [Export] private float _burnTime = 10f;

    [ExportGroup("Visual")]
    [Export] private NodePath _progressBarPath;

    [ExportGroup("Shop / Expansion")]
    [Export] public bool IsPurchased { get; set; } = true;
    [Export] public int PurchaseCost { get; set; } = 300;

    // ========== PRIVATE FIELDS ==========
    private State _currentState = State.Idle;
    private float _timer;
    private ProcessingRecipeSO _currentRecipe;
    private StationProgressBarUI _progressBar;
    private Label3D _stationLabel;
    private int _upgradeLevel = 1;
    private int _selectedRecipeIndex = 0;
    private bool _playedWarningSound = false;

    public State CurrentState => _currentState;
    public int UpgradeLevel => _upgradeLevel;
    public int MaxUpgradeLevel => 3;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        base._Ready();

        if (_progressBarPath != null && !_progressBarPath.IsEmpty)
        {
            _progressBar = GetNodeOrNull<StationProgressBarUI>(_progressBarPath);
        }
        else
        {
            _progressBar = GetNodeOrNull<StationProgressBarUI>("ProgressBar");
        }

        _progressBar?.Hide();
        _stationLabel = GetNodeOrNull<Label3D>("StationLabel");

        if (_processingRecipes == null || _processingRecipes.Length == 0)
        {
            AutoLoadRecipes();
        }

        UpdateLabel();

        if (_canBurn && _burnedOutputSO == null)
        {
            _burnedOutputSO = GD.Load<DairyObjectSO>("res://Resources/DairyObjects/SusuGosong.tres");
        }

        ApplyPurchasedState();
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
    }

    private void AutoLoadRecipes()
    {
        string nodeName = Name.ToString().ToLower();

        if (nodeName.Contains("pasteurisasi"))
        {
            var recipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/PasteurisasiRecipe.tres");
            if (recipe != null)
            {
                _processingRecipes = new[] { recipe };
            }
        }
        else if (nodeName.Contains("fermentasi"))
        {
            var yogurtRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiYogurtRecipe.tres");
            var kejuRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiKejuRecipe.tres");
            var mentegaRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiMentegaRecipe.tres");
            var esKrimRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiEsKrimRecipe.tres");

            var recipes = new System.Collections.Generic.List<ProcessingRecipeSO>();
            if (yogurtRecipe != null) recipes.Add(yogurtRecipe);
            if (kejuRecipe != null) recipes.Add(kejuRecipe);
            if (mentegaRecipe != null) recipes.Add(mentegaRecipe);
            if (esKrimRecipe != null) recipes.Add(esKrimRecipe);

            if (recipes.Count > 0)
            {
                _processingRecipes = recipes.ToArray();
            }
        }
    }

    public override void _Process(double delta)
    {
        if (GameManager.Instance != null &&
            (GameManager.Instance.CurrentState == GameManager.GameState.Shopping ||
             GameManager.Instance.CurrentState == GameManager.GameState.GameOver ||
             GameManager.Instance.CurrentState == GameManager.GameState.Paused))
        {
            return;
        }

        switch (_currentState)
        {
            case State.Idle:
                break;

            case State.Processing:
                _timer += (float)delta;
                float effectiveTime = GetEffectiveProcessingTime();
                float processingProgress = _timer / effectiveTime;
                EmitSignal(SignalName.OnProgressChanged, processingProgress);
                _progressBar?.UpdateProgress(processingProgress, (int)State.Processing);
                UpdateStatusLabel(processingProgress);

                if (_timer >= effectiveTime)
                {
                    // Pertahankan QualityBonus dari bahan mentah
                    int qualityBonus = GetDairyObject().QualityBonus;
                    DairyObjectSO outputSO = _currentRecipe.Output;
                    GetDairyObject().DestroySelf();
                    DairyObject.SpawnDairyObject(outputSO, this, qualityBonus);

                    _timer = 0f;
                    _playedWarningSound = false;
                    ChangeState(State.Done);
                    UpdateStatusLabel(0f);
                    SoundManager.Instance?.Play("done");

                    // Jika Lv 3 (auto-stop), progress bar langsung penuh hijau
                    if (_upgradeLevel >= 3 || !_canBurn)
                    {
                        _progressBar?.UpdateProgress(1f, (int)State.Processing);
                    }

                    GD.Print($"[{Name}] {_currentRecipe.ProcessName} selesai! → {outputSO.ObjectName}");
                }
                break;

            case State.Done:
                // Lv 3 memiliki fitur Auto-Stop (tidak bisa gosong!)
                if (_canBurn && _upgradeLevel < 3)
                {
                    _timer += (float)delta;
                    float burnProgress = _timer / _burnTime;
                    EmitSignal(SignalName.OnProgressChanged, burnProgress);
                    _progressBar?.UpdateProgress(burnProgress, (int)State.Done);
                    UpdateStatusLabel(burnProgress);

                    if (burnProgress >= 0.55f && !_playedWarningSound)
                    {
                        _playedWarningSound = true;
                        SoundManager.Instance?.Play("warning");
                    }

                    if (_timer >= _burnTime)
                    {
                        if (_burnedOutputSO != null)
                        {
                            GetDairyObject().DestroySelf();
                            DairyObject.SpawnDairyObject(_burnedOutputSO, this);
                        }
                        ChangeState(State.Burned);
                        UpdateStatusLabel(1f);
                        SoundManager.Instance?.Play("burned");
                        GD.Print($"[{Name}] Produk GOSONG! 🔥");
                    }
                }
                break;

            case State.Burned:
                _progressBar?.UpdateProgress(1f, (int)State.Burned);
                break;
        }
    }

    // ========== INTERACTION ==========

    public override void Interact(Player player)
    {
        if (!HasDairyObject())
        {
            if (player.HasDairyObject())
            {
                DairyObjectSO inputSO = player.GetDairyObject().DairyObjectSO;
                ProcessingRecipeSO recipe = GetRecipeForInput(inputSO);

                if (recipe != null)
                {
                    player.GetDairyObject().SetDairyObjectParent(this);
                    _currentRecipe = recipe;
                    _timer = 0f;
                    ChangeState(State.Processing);
                    GD.Print($"[{Name}] Mulai {recipe.ProcessName}: {inputSO.ObjectName} → {recipe.Output.ObjectName} ({GetEffectiveProcessingTime():0.0}s)");
                }
                else
                {
                    GD.Print($"[{Name}] {inputSO.ObjectName} tidak bisa diproses di sini!");
                }
            }
        }
        else
        {
            if (!player.HasDairyObject())
            {
                GetDairyObject().SetDairyObjectParent(player);
                ResetStation();
                GD.Print($"[{Name}] Player mengambil hasil");
            }
            else if (player.GetDairyObject().TryGetPaket(out PaketDairy paket))
            {
                // Player pegang PaketDairy → langsung masukkan hasil ke dalam paket!
                DairyObject stationObj = GetDairyObject();
                if (paket.TryAddIngredient(stationObj.DairyObjectSO))
                {
                    paket.QualityBonus += stationObj.QualityBonus;
                    stationObj.DestroySelf();
                    ResetStation();
                }
            }
        }
    }

    /// <summary>
    /// InteractAlternate (tombol F): untuk Mesin Fermentasi yang punya >1 resep (Yogurt / Keju),
    /// bisa mengganti target resep baik saat Idle maupun saat sedang memproses!
    /// </summary>
    public override void InteractAlternate(Player player)
    {
        if (_processingRecipes == null || _processingRecipes.Length <= 1) return;
        if (_currentState == State.Done || _currentState == State.Burned) return;

        if (_currentState == State.Processing && _currentRecipe != null)
        {
            // Saat sedang memproses, hanya pindah ke resep lain yang input-nya sama
            for (int i = 1; i < _processingRecipes.Length; i++)
            {
                int nextIdx = (_selectedRecipeIndex + i) % _processingRecipes.Length;
                if (_processingRecipes[nextIdx].Input == _currentRecipe.Input)
                {
                    _selectedRecipeIndex = nextIdx;
                    _currentRecipe = _processingRecipes[_selectedRecipeIndex];
                    _timer = 0f;
                    break;
                }
            }
        }
        else
        {
            _selectedRecipeIndex = (_selectedRecipeIndex + 1) % _processingRecipes.Length;
        }

        UpdateLabel();
        GD.Print($"[{Name}] Mode diganti ke: {_processingRecipes[_selectedRecipeIndex].ProcessName} → {_processingRecipes[_selectedRecipeIndex].Output.ObjectName}");
    }

    // ========== HELPERS ==========

    private float GetEffectiveProcessingTime()
    {
        float multiplier = _upgradeLevel switch
        {
            2 => 0.7f,   // 30% lebih cepat
            3 => 0.5f,   // 2x lebih cepat
            _ => 1.0f
        };
        return _currentRecipe.ProcessingTime * multiplier;
    }

    private ProcessingRecipeSO GetRecipeForInput(DairyObjectSO input)
    {
        if (_processingRecipes == null || _processingRecipes.Length == 0 || input == null) return null;

        if (_processingRecipes.Length > 1 && _selectedRecipeIndex >= 0 && _selectedRecipeIndex < _processingRecipes.Length)
        {
            ProcessingRecipeSO selected = _processingRecipes[_selectedRecipeIndex];
            if (selected.Input != null && selected.Input.ObjectName == input.ObjectName)
            {
                return selected;
            }

            // Input tidak cocok dengan mode yang dipilih → beri tahu pemain (jangan diam-diam buat produk lain)
            GameManager.Instance?.ShowNotification(
                $"⚠️ {selected.Output.ObjectName} butuh {selected.Input.ObjectName}! (Tekan F ganti mode)");
            return null;
        }

        foreach (ProcessingRecipeSO recipe in _processingRecipes)
        {
            if (recipe.Input != null && recipe.Input.ObjectName == input.ObjectName)
            {
                return recipe;
            }
        }
        return null;
    }

    public bool HasRecipeForInput(DairyObjectSO input) => GetRecipeForInput(input) != null;

    private void ResetStation()
    {
        _currentState = State.Idle;
        _timer = 0f;
        _currentRecipe = null;
        _progressBar?.Hide();
        EmitSignal(SignalName.OnStateChanged, (int)State.Idle);
        UpdateLabel();
    }

    private void ChangeState(State newState)
    {
        _currentState = newState;
        EmitSignal(SignalName.OnStateChanged, (int)newState);
    }

    private void UpdateStatusLabel(float progress)
    {
        if (_stationLabel == null) return;

        switch (_currentState)
        {
            case State.Processing:
                int pct = Mathf.Clamp(Mathf.RoundToInt(progress * 100f), 0, 100);
                _stationLabel.Modulate = new Color(1f, 0.95f, 0.4f); // Kuning
                _stationLabel.Text = $"⏳ {_currentRecipe?.Output.ObjectName ?? "Proses"}... {pct}%";
                break;

            case State.Done:
                if (_canBurn && _upgradeLevel < 3 && progress >= 0.55f)
                {
                    // Peringatan hampir gosong!
                    _stationLabel.Modulate = new Color(1f, 0.35f, 0.1f); // Oranye-merah
                    _stationLabel.Text = "⚠️ CEPAT AMBIL!\nHampir Gosong!";
                }
                else
                {
                    _stationLabel.Modulate = new Color(0.3f, 1f, 0.4f); // Hijau terang
                    _stationLabel.Text = $"✅ SIAP AMBIL!\n({_currentRecipe?.Output.ObjectName ?? "Selesai"})";
                }
                break;

            case State.Burned:
                _stationLabel.Modulate = new Color(1f, 0.2f, 0.2f); // Merah
                _stationLabel.Text = "🔥 GOSONG!\nBuang ke Limbah";
                break;
        }
    }

    private void UpdateLabel()
    {
        if (_stationLabel == null) return;
        _stationLabel.Modulate = new Color(1f, 1f, 1f);
        string baseName = Name.ToString().Contains("Pasteurisasi") ? "🔥 Pasteurisasi" : "🫙 Fermentasi";
        string modeTag = "";
        if (_processingRecipes != null && _processingRecipes.Length > 1 && _selectedRecipeIndex < _processingRecipes.Length)
        {
            var selected = _processingRecipes[_selectedRecipeIndex];
            modeTag = $"\nMode: {selected.Output.ObjectName} [F]\n(Butuh: {selected.Input.ObjectName})";
        }
        string autoTag = (_canBurn && _upgradeLevel >= 3) ? " [AUTO]" : "";
        _stationLabel.Text = $"{baseName} (Lv.{_upgradeLevel}{autoTag}){modeTag}";
    }

    // ========== IUpgradeable IMPLEMENTATION ==========

    public string GetUpgradeTitle()
    {
        string baseName = Name.ToString().Contains("Pasteurisasi") ? "Mesin Pasteurisasi" : "Mesin Fermentasi";
        if (!IsPurchased) return $"🆕 Beli {baseName} Baru";
        return $"{baseName} (Lv.{_upgradeLevel})";
    }

    public string GetUpgradeDescription()
    {
        if (!IsPurchased) return "Tambah 1 unit mesin ekstra di peternakan!";
        return _upgradeLevel switch
        {
            1 => "Kecepatan proses +30%",
            2 => _canBurn ? "Kecepatan 2x + Auto-Stop (Anti Gosong!)" : "Kecepatan proses 2x lipat!",
            _ => "Level Maksimal (MAX)"
        };
    }

    public int GetUpgradeCost()
    {
        if (!IsPurchased) return PurchaseCost;
        return _upgradeLevel switch
        {
            1 => 80,
            2 => 200,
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
                GameManager.Instance.ShowNotification($"🆕 {Name} berhasil dibeli!");
                GD.Print($"[{Name}] Mesin baru dibeli dan diaktifkan!");
                return true;
            }
            return false;
        }

        if (GameManager.Instance.SpendMoney(cost))
        {
            _upgradeLevel++;
            UpdateLabel();
            SoundManager.Instance?.Play("upgrade");
            GD.Print($"[{Name}] Upgraded ke Lv.{_upgradeLevel}!");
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
