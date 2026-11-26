using Godot;

/// <summary>
/// StasiunPemrosesan — station generik yang memproses DairyObject dengan state machine.
/// Mirip dengan StoveCounter di Kitchen Chaos (Unity).
/// Dipakai oleh Mesin Pasteurisasi DAN Mesin Fermentasi (konfigurasi beda via Export).
///
/// State Machine:
///   Idle → [player taruh bahan] → Processing → [timer selesai] → Done → [terlalu lama] → Burned
///   Pada state apa pun, player bisa ambil hasilnya → kembali ke Idle.
/// </summary>
public partial class StasiunPemrosesan : BaseStation
{
    // ========== ENUMS ==========
    public enum State { Idle, Processing, Done, Burned }

    // ========== SIGNALS ==========
    [Signal] public delegate void OnStateChangedEventHandler(int newState);
    [Signal] public delegate void OnProgressChangedEventHandler(float progressNormalized);

    // ========== EXPORTS ==========
    [ExportGroup("Processing Recipes")]
    /// <summary>Daftar resep yang bisa diproses di station ini.</summary>
    [Export] private ProcessingRecipeSO[] _processingRecipes;

    [ExportGroup("Burn Settings")]
    /// <summary>Apakah hasil bisa gosong jika dibiarkan terlalu lama?</summary>
    [Export] private bool _canBurn = true;

    /// <summary>DairyObjectSO untuk hasil gosong.</summary>
    [Export] private DairyObjectSO _burnedOutputSO;

    /// <summary>Waktu sebelum hasil menjadi gosong (setelah Done).</summary>
    [Export] private float _burnTime = 8f;

    [ExportGroup("Visual")]
    /// <summary>Node progress bar 3D di atas station.</summary>
    [Export] private NodePath _progressBarPath;

    // ========== PRIVATE FIELDS ==========
    private State _currentState = State.Idle;
    private float _timer;
    private ProcessingRecipeSO _currentRecipe;
    private StationProgressBarUI _progressBar;

    /// <summary>State saat ini (untuk UI dan external query).</summary>
    public State CurrentState => _currentState;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        base._Ready();

        // Coba ambil progress bar jika ada
        if (_progressBarPath != null && !_progressBarPath.IsEmpty)
        {
            _progressBar = GetNodeOrNull<StationProgressBarUI>(_progressBarPath);
        }
        else
        {
            _progressBar = GetNodeOrNull<StationProgressBarUI>("ProgressBar");
        }

        _progressBar?.Hide();

        // Auto-load recipes berdasarkan nama node jika belum di-assign
        if (_processingRecipes == null || _processingRecipes.Length == 0)
        {
            AutoLoadRecipes();
        }

        // Auto-load burned output jika canBurn aktif tapi belum di-assign
        if (_canBurn && _burnedOutputSO == null)
        {
            _burnedOutputSO = GD.Load<DairyObjectSO>("res://Resources/DairyObjects/SusuGosong.tres");
            if (_burnedOutputSO != null)
                GD.Print($"[{Name}] Auto-loaded SusuGosong resource");
        }
    }

    /// <summary>Auto-load recipes berdasarkan nama node (Pasteurisasi atau Fermentasi).</summary>
    private void AutoLoadRecipes()
    {
        string nodeName = Name.ToString().ToLower();

        if (nodeName.Contains("pasteurisasi"))
        {
            var recipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/PasteurisasiRecipe.tres");
            if (recipe != null)
            {
                _processingRecipes = new[] { recipe };
                GD.Print($"[{Name}] Auto-loaded PasteurisasiRecipe");
            }
        }
        else if (nodeName.Contains("fermentasi"))
        {
            var yogurtRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiYogurtRecipe.tres");
            var kejuRecipe = GD.Load<ProcessingRecipeSO>("res://Resources/Recipes/FermentasiKejuRecipe.tres");

            var recipes = new System.Collections.Generic.List<ProcessingRecipeSO>();
            if (yogurtRecipe != null) recipes.Add(yogurtRecipe);
            if (kejuRecipe != null) recipes.Add(kejuRecipe);

            if (recipes.Count > 0)
            {
                _processingRecipes = recipes.ToArray();
                GD.Print($"[{Name}] Auto-loaded {recipes.Count} fermentasi recipes");
            }
        }

        if (_processingRecipes == null || _processingRecipes.Length == 0)
        {
            GD.PrintErr($"[{Name}] Tidak ada recipes! Assign manual di Inspector.");
        }
    }

    public override void _Process(double delta)
    {
        switch (_currentState)
        {
            case State.Idle:
                // Tidak ada yang diproses
                break;

            case State.Processing:
                _timer += (float)delta;
                float processingProgress = _timer / _currentRecipe.ProcessingTime;
                EmitSignal(SignalName.OnProgressChanged, processingProgress);
                _progressBar?.UpdateProgress(processingProgress, (int)State.Processing);

                if (_timer >= _currentRecipe.ProcessingTime)
                {
                    // Proses selesai! Ganti objek ke hasil output
                    DairyObjectSO outputSO = _currentRecipe.Output;
                    GetDairyObject().DestroySelf();
                    DairyObject.SpawnDairyObject(outputSO, this);

                    _timer = 0f;
                    ChangeState(State.Done);

                    GD.Print($"[{Name}] {_currentRecipe.ProcessName} selesai! → {outputSO.ObjectName}");
                }
                break;

            case State.Done:
                if (_canBurn)
                {
                    _timer += (float)delta;
                    float burnProgress = _timer / _burnTime;
                    EmitSignal(SignalName.OnProgressChanged, burnProgress);
                    _progressBar?.UpdateProgress(burnProgress, (int)State.Done);

                    if (_timer >= _burnTime)
                    {
                        // GOSONG!
                        if (_burnedOutputSO != null)
                        {
                            GetDairyObject().DestroySelf();
                            DairyObject.SpawnDairyObject(_burnedOutputSO, this);
                        }
                        ChangeState(State.Burned);
                        GD.Print($"[{Name}] Produk GOSONG! 🔥");
                    }
                }
                break;

            case State.Burned:
                // Menunggu player mengambil (dan membuang) produk gosong
                _progressBar?.UpdateProgress(1f, (int)State.Burned);
                break;
        }
    }

    // ========== INTERACTION ==========

    /// <summary>
    /// Interact (tombol E):
    /// - Station kosong + player punya bahan yang valid → mulai proses
    /// - Station ada barang + player kosong → ambil hasil
    /// - Station ada barang + player punya barang → tukar (jika valid)
    /// </summary>
    public override void Interact(Player player)
    {
        if (!HasDairyObject())
        {
            // Station kosong
            if (player.HasDairyObject())
            {
                DairyObjectSO inputSO = player.GetDairyObject().DairyObjectSO;
                ProcessingRecipeSO recipe = GetRecipeForInput(inputSO);

                if (recipe != null)
                {
                    // Ada resep yang cocok → taruh dan mulai proses
                    player.GetDairyObject().SetDairyObjectParent(this);
                    _currentRecipe = recipe;
                    _timer = 0f;
                    ChangeState(State.Processing);
                    GD.Print($"[{Name}] Mulai {recipe.ProcessName}: {inputSO.ObjectName} → {recipe.Output.ObjectName} ({recipe.ProcessingTime}s)");
                }
                else
                {
                    GD.Print($"[{Name}] {inputSO.ObjectName} tidak bisa diproses di sini!");
                }
            }
        }
        else
        {
            // Station ada barang
            if (!player.HasDairyObject())
            {
                // Player kosong → ambil barang dari station
                GetDairyObject().SetDairyObjectParent(player);
                ResetStation();
                GD.Print($"[{Name}] Player mengambil hasil");
            }
            else
            {
                // Kedua-duanya punya barang → coba tukar jika yang di player valid
                DairyObjectSO playerInputSO = player.GetDairyObject().DairyObjectSO;
                ProcessingRecipeSO recipe = GetRecipeForInput(playerInputSO);

                if (recipe != null && (_currentState == State.Idle || _currentState == State.Burned))
                {
                    // Tukar: ambil yang di station, taruh yang baru
                    DairyObject stationObj = GetDairyObject();
                    stationObj.SetDairyObjectParent(player);

                    // Player sekarang pegang yang lama, yang baru masih di player...
                    // Sebenarnya perlu logic lebih kompleks untuk tukar, skip dulu
                    GD.Print($"[{Name}] Tidak bisa tukar saat sedang proses");
                }
            }
        }
    }

    // ========== HELPERS ==========

    /// <summary>Cari resep yang cocok untuk input DairyObjectSO tertentu.</summary>
    private ProcessingRecipeSO GetRecipeForInput(DairyObjectSO input)
    {
        if (_processingRecipes == null) return null;

        foreach (ProcessingRecipeSO recipe in _processingRecipes)
        {
            if (recipe.Input == input)
            {
                return recipe;
            }
        }
        return null;
    }

    /// <summary>Apakah ada resep untuk input ini?</summary>
    public bool HasRecipeForInput(DairyObjectSO input) => GetRecipeForInput(input) != null;

    /// <summary>Reset station ke state Idle.</summary>
    private void ResetStation()
    {
        _currentState = State.Idle;
        _timer = 0f;
        _currentRecipe = null;
        _progressBar?.Hide();
        EmitSignal(SignalName.OnStateChanged, (int)State.Idle);
    }

    /// <summary>Ganti state dan emit signal.</summary>
    private void ChangeState(State newState)
    {
        _currentState = newState;
        EmitSignal(SignalName.OnStateChanged, (int)newState);
    }
}
