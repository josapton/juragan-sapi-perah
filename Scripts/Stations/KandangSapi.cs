using Godot;

/// <summary>
/// KandangSapi — sumber susu mentah. Pemain berinteraksi untuk mendapatkan susu.
/// Mirip dengan ContainerCounter di Kitchen Chaos (Unity).
/// Menyediakan DairyObject baru setiap kali pemain interact.
/// </summary>
public partial class KandangSapi : BaseStation
{
    /// <summary>DairyObjectSO yang akan di-spawn (Susu Mentah).</summary>
    [Export] private DairyObjectSO _susuMentahSO;

    public override void _Ready()
    {
        base._Ready();

        // Auto-load SusuMentah resource jika belum di-assign di Inspector
        if (_susuMentahSO == null)
        {
            _susuMentahSO = GD.Load<DairyObjectSO>("res://Resources/DairyObjects/SusuMentah.tres");
            if (_susuMentahSO != null)
            {
                GD.Print($"[{Name}] Auto-loaded SusuMentah resource");
            }
            else
            {
                GD.PrintErr($"[{Name}] Tidak bisa load SusuMentah.tres!");
            }
        }
    }

    /// <summary>
    /// Interaksi utama (tombol E):
    /// - Jika player kosong → spawn susu mentah dan berikan ke player
    /// - Jika player sudah pegang barang → tidak bisa ambil
    /// </summary>
    public override void Interact(Player player)
    {
        if (!player.HasDairyObject())
        {
            // Player kosong → berikan susu mentah baru
            if (_susuMentahSO != null && _susuMentahSO.Prefab != null)
            {
                DairyObject.SpawnDairyObject(_susuMentahSO, player);
                GD.Print("[KandangSapi] Sapi diperah! Susu mentah diberikan ke player");
            }
            else
            {
                GD.PrintErr("[KandangSapi] SusuMentahSO atau Prefab belum di-set!");
            }
        }
        else
        {
            GD.Print("[KandangSapi] Player sudah membawa barang, tidak bisa memerah");
        }
    }
}
