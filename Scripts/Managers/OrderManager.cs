using Godot;
using System.Collections.Generic;

/// <summary>
/// OrderManager — mengelola pesanan customer yang masuk secara random.
/// Mendukung pesanan single-item maupun multi-item (menggunakan PaketDairy).
/// </summary>
public partial class OrderManager : Node
{
    // ========== SIGNALS ==========
    [Signal] public delegate void OnOrderSpawnedEventHandler();
    [Signal] public delegate void OnOrderCompletedEventHandler();
    [Signal] public delegate void OnOrderExpiredEventHandler();

    // ========== EXPORTS ==========
    [ExportGroup("Order Settings")]
    [Export] private RecipeSO[] _availableRecipes;
    [Export] private float _spawnOrderInterval = 10f;
    [Export] private int _maxOrders = 4;
    [Export] private float _orderTimeout = 75f;

    // ========== PRIVATE ==========
    private readonly List<OrderData> _waitingOrders = new();
    private float _spawnTimer;

    public IReadOnlyList<OrderData> WaitingOrders => _waitingOrders.AsReadOnly();

    public class OrderData
    {
        public RecipeSO Recipe;
        public float TimeRemaining;
        public bool IsExpired => TimeRemaining <= 0f;
    }

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        // Auto-load semua RecipeSO jika belum di-assign
        if (_availableRecipes == null || _availableRecipes.Length == 0)
        {
            AutoLoadRecipes();
        }

        _spawnTimer = _spawnOrderInterval - 2f;
        GD.Print($"[OrderManager] Ready! {_availableRecipes?.Length ?? 0} recipes available.");
    }

    private void AutoLoadRecipes()
    {
        string[] paths =
        {
            "res://Resources/Recipes/RecipeSusuSegar.tres",
            "res://Resources/Recipes/RecipeYogurt.tres",
            "res://Resources/Recipes/RecipeKeju.tres",
            "res://Resources/Recipes/RecipeMentega.tres",
            "res://Resources/Recipes/RecipeEsKrim.tres",
            "res://Resources/Recipes/RecipePaketDeluxe.tres"
        };

        var loaded = new List<RecipeSO>();
        foreach (string path in paths)
        {
            var recipe = GD.Load<RecipeSO>(path);
            if (recipe != null) loaded.Add(recipe);
        }

        _availableRecipes = loaded.ToArray();
    }

    public override void _Process(double delta)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGamePlaying()) return;

        // Spawn langsung jika belum ada pesanan sama sekali
        _spawnTimer += (float)delta;
        if ((_waitingOrders.Count == 0 || _spawnTimer >= _spawnOrderInterval) && _waitingOrders.Count < _maxOrders)
        {
            _spawnTimer = 0f;
            SpawnOrder();
        }

        if (_orderTimeout > 0)
        {
            for (int i = _waitingOrders.Count - 1; i >= 0; i--)
            {
                _waitingOrders[i].TimeRemaining -= (float)delta;
                if (_waitingOrders[i].IsExpired)
                {
                    GD.Print($"[OrderManager] ❌ Pesanan expired: {_waitingOrders[i].Recipe.RecipeName}");
                    _waitingOrders.RemoveAt(i);
                    EmitSignal(SignalName.OnOrderExpired);
                }
            }
        }
    }

    // ========== PUBLIC METHODS ==========

    /// <summary>
    /// Coba deliver pesanan — mendukung single-item maupun PaketDairy multi-item!
    /// </summary>
    public bool TryDeliverOrder(DairyObject dairyObject)
    {
        if (_availableRecipes == null || _availableRecipes.Length == 0) return false;

        bool isPaket = dairyObject.TryGetPaket(out PaketDairy paket);

        for (int i = 0; i < _waitingOrders.Count; i++)
        {
            RecipeSO recipe = _waitingOrders[i].Recipe;
            if (recipe.RequiredItems == null || recipe.RequiredItems.Length == 0) continue;

            bool matched = false;

            if (isPaket)
            {
                matched = DoesPaketMatchRecipe(paket, recipe);
            }
            else if (recipe.RequiredItems.Length == 1)
            {
                matched = recipe.RequiredItems[0].ObjectName == dairyObject.DairyObjectSO.ObjectName;
            }

            if (matched)
            {
                int reward = recipe.RewardMoney + dairyObject.QualityBonus;

                float timeRatio = _orderTimeout > 0 ? _waitingOrders[i].TimeRemaining / _orderTimeout : 0f;
                if (timeRatio > 0.5f)
                {
                    int speedBonus = Mathf.RoundToInt(recipe.RewardMoney * 0.25f);
                    reward += speedBonus;
                    GD.Print($"[OrderManager] ⚡ Speed bonus! +${speedBonus}");
                }

                GameManager.Instance.AddMoney(reward);
                GameManager.Instance.DeliverySuccess();
                GameManager.Instance.ShowNotification($"✅ +${reward}! {recipe.RecipeName}");
                SoundManager.Instance?.Play("cash");

                _waitingOrders.RemoveAt(i);
                EmitSignal(SignalName.OnOrderCompleted);

                GD.Print($"[OrderManager] ✅ Pesanan terpenuhi: {recipe.RecipeName} → +${reward}");
                return true;
            }
        }

        return false;
    }

    private static bool DoesPaketMatchRecipe(PaketDairy paket, RecipeSO recipe)
    {
        if (paket.ContentList.Count != recipe.RequiredItems.Length) return false;

        foreach (DairyObjectSO required in recipe.RequiredItems)
        {
            bool found = false;
            foreach (DairyObjectSO inPaket in paket.ContentList)
            {
                if (inPaket.ObjectName == required.ObjectName)
                {
                    found = true;
                    break;
                }
            }
            if (!found) return false;
        }
        return true;
    }

    // ========== PRIVATE ==========

    private void SpawnOrder()
    {
        if (_availableRecipes == null || _availableRecipes.Length == 0) return;

        // Tahap 1: hanya pesanan single item dulu; Tahap 2+: semua termasuk Paket Deluxe
        int stage = GameManager.Instance?.CurrentStage ?? 1;
        var eligible = new List<RecipeSO>();
        foreach (var r in _availableRecipes)
        {
            if (stage == 1 && r.RequiredItems != null && r.RequiredItems.Length > 1) continue;
            eligible.Add(r);
        }
        if (eligible.Count == 0) eligible.AddRange(_availableRecipes);

        int randomIndex = (int)(GD.Randf() * eligible.Count);
        RecipeSO recipe = eligible[randomIndex];

        OrderData newOrder = new OrderData
        {
            Recipe = recipe,
            TimeRemaining = _orderTimeout
        };

        _waitingOrders.Add(newOrder);
        EmitSignal(SignalName.OnOrderSpawned);

        GD.Print($"[OrderManager] 📋 Pesanan baru: {recipe.RecipeName} (${recipe.RewardMoney})");
    }
}
