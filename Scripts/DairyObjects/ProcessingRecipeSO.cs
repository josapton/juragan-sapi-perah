using Godot;

/// <summary>
/// ProcessingRecipeSO — mendefinisikan transformasi satu DairyObject ke DairyObject lain.
/// Mirip dengan CuttingRecipeSO / FryingRecipeSO di Kitchen Chaos (Unity).
/// Contoh: Susu Mentah → Susu Segar (pasteurisasi), Susu Mentah → Yogurt (fermentasi).
/// </summary>
[GlobalClass]
public partial class ProcessingRecipeSO : Resource
{
    /// <summary>Input DairyObject (misalnya: Susu Mentah).</summary>
    [Export] public DairyObjectSO Input { get; set; }

    /// <summary>Output DairyObject (misalnya: Susu Segar).</summary>
    [Export] public DairyObjectSO Output { get; set; }

    /// <summary>Waktu proses dalam detik.</summary>
    [Export] public float ProcessingTime { get; set; } = 5f;

    /// <summary>Nama proses untuk UI (misalnya: "Pasteurisasi", "Fermentasi").</summary>
    [Export] public string ProcessName { get; set; } = "Memproses";
}
