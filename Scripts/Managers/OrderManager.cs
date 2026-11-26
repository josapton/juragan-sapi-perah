using Godot;
using System.Collections.Generic;

/// <summary>
/// OrderManager — mengelola pesanan customer yang masuk secara random.
/// Mirip dengan DeliveryManager di Kitchen Chaos (Unity).
/// Pesanan muncul secara berkala, pemain harus memenuhinya sebelum timeout.
/// </summary>
public partial class OrderManager : Node
{
    // ========== SIGNALS ==========
    [Signal] public delegate void OnOrderSpawnedEventHandler();
    [Signal] public delegate void OnOrderCompletedEventHandler();
    [Signal] public delegate void OnOrderExpiredEventHandler();

    // ========== EXPORTS ==========
    [ExportGroup("Order Settings")]
    /// <summary>Daftar resep yang bisa dipesan customer.</summary>
    [Export] private RecipeSO[] _availableRecipes;

    /// <summary>Interval spawn pesanan baru (detik).</summary>
    [Export] private float _spawnOrderInterval = 10f;

    /// <summary>Maksimal pesanan aktif bersamaan.</summary>
    [Export] private int _maxOrders = 4;

    /// <summary>Waktu timeout per pesanan (detik). 0 = tidak ada timeout.</summary>
    [Export] private float _orderTimeout = 60f;

    // ========== PRIVATE ==========
    private readonly List<OrderData> _waitingOrders = new();
    private float _spawnTimer;

    /// <summary>Data pesanan aktif.</summary>
    public IReadOnlyList<OrderData> WaitingOrders => _waitingOrders.AsReadOnly();

    // ========== ORDER DATA CLASS ==========
    public class OrderData
    {
        public RecipeSO Recipe;
        public float TimeRemaining;
        public bool IsExpired => TimeRemaining <= 0f;
    }

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        // Spawn pesanan pertama setelah delay singkat
        _spawnTimer = _spawnOrderInterval - 3f;
        GD.Print($"[OrderManager] Ready! {_availableRecipes?.Length ?? 0} recipes available.");
    }

    public override void _Process(double delta)
    {
        // Hanya proses saat game berjalan (dengan null-check untuk safety)
        if (GameManager.Instance == null || !GameManager.Instance.IsGamePlaying()) return;

        // Timer spawn pesanan baru
        _spawnTimer += (float)delta;
        if (_spawnTimer >= _spawnOrderInterval && _waitingOrders.Count < _maxOrders)
        {
            _spawnTimer = 0f;
            SpawnOrder();
        }

        // Update timeout setiap pesanan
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
    /// Coba deliver pesanan. Cocokkan DairyObject dengan pesanan yang ada.
    /// Return true jika berhasil fulfill pesanan.
    /// </summary>
    public bool TryDeliverOrder(DairyObject dairyObject)
    {
        if (_availableRecipes == null || _availableRecipes.Length == 0) return false;

        DairyObjectSO deliveredSO = dairyObject.DairyObjectSO;

        for (int i = 0; i < _waitingOrders.Count; i++)
        {
            RecipeSO recipe = _waitingOrders[i].Recipe;

            // Untuk Phase 2: single-item order matching
            if (recipe.RequiredItems != null && recipe.RequiredItems.Length == 1)
            {
                if (recipe.RequiredItems[0] == deliveredSO)
                {
                    // Match! Fulfill order
                    int reward = recipe.RewardMoney;

                    // Bonus untuk pengiriman cepat (>50% waktu tersisa)
                    float timeRatio = _waitingOrders[i].TimeRemaining / _orderTimeout;
                    if (timeRatio > 0.5f)
                    {
                        int speedBonus = Mathf.RoundToInt(reward * 0.25f);
                        reward += speedBonus;
                        GD.Print($"[OrderManager] ⚡ Speed bonus! +${speedBonus}");
                    }

                    GameManager.Instance.AddMoney(reward);
                    GameManager.Instance.DeliverySuccess();

                    _waitingOrders.RemoveAt(i);
                    EmitSignal(SignalName.OnOrderCompleted);

                    GD.Print($"[OrderManager] ✅ Pesanan terpenuhi: {recipe.RecipeName} → +${reward}");
                    return true;
                }
            }
        }

        return false;
    }

    // ========== PRIVATE ==========

    /// <summary>Spawn pesanan baru secara random.</summary>
    private void SpawnOrder()
    {
        if (_availableRecipes == null || _availableRecipes.Length == 0)
        {
            GD.PrintErr("[OrderManager] Tidak ada recipe yang tersedia!");
            return;
        }

        int randomIndex = (int)(GD.Randf() * _availableRecipes.Length);
        RecipeSO recipe = _availableRecipes[randomIndex];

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
