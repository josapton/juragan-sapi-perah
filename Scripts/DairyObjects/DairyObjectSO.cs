using Godot;

/// <summary>
/// Resource data untuk DairyObject — pengganti ScriptableObject di Unity.
/// Menyimpan informasi tentang jenis produk dairy (susu mentah, yogurt, dll).
/// Mirip dengan KitchenObjectSO di Kitchen Chaos.
/// </summary>
[GlobalClass]
public partial class DairyObjectSO : Resource
{
    /// <summary>Nama produk dairy (misalnya: "Susu Mentah", "Yogurt").</summary>
    [Export] public string ObjectName { get; set; } = "";

    /// <summary>Scene prefab untuk produk ini (3D model + script).</summary>
    [Export] public PackedScene Prefab { get; set; }

    /// <summary>Icon/sprite untuk UI (order list, HUD).</summary>
    [Export] public Texture2D Icon { get; set; }

    /// <summary>Harga jual dasar produk ini.</summary>
    [Export] public int BasePrice { get; set; } = 10;
}
