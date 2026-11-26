using Godot;

/// <summary>
/// RecipeSO — mendefinisikan pesanan customer (order).
/// Mirip dengan RecipeSO di Kitchen Chaos (Unity).
/// Contoh pesanan: "Susu Segar" → butuh 1x Susu Segar.
/// </summary>
[GlobalClass]
public partial class RecipeSO : Resource
{
    /// <summary>Nama pesanan (misalnya: "Susu Segar 1L", "Paket Dairy").</summary>
    [Export] public string RecipeName { get; set; } = "";

    /// <summary>Item yang dibutuhkan untuk memenuhi pesanan ini.</summary>
    [Export] public DairyObjectSO[] RequiredItems { get; set; }

    /// <summary>Uang yang didapat saat pesanan berhasil dikirim.</summary>
    [Export] public int RewardMoney { get; set; } = 50;
}
