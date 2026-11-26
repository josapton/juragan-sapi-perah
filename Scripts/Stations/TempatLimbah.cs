using Godot;

/// <summary>
/// TempatLimbah — tempat membuang DairyObject yang tidak diinginkan.
/// Mirip dengan TrashCounter di Kitchen Chaos (Unity).
/// </summary>
public partial class TempatLimbah : BaseStation
{
    /// <summary>
    /// Interaksi utama (tombol E):
    /// - Jika player pegang barang → buang barang tersebut
    /// </summary>
    public override void Interact(Player player)
    {
        if (player.HasDairyObject())
        {
            player.GetDairyObject().DestroySelf();
            GD.Print("[TempatLimbah] Barang dibuang ke tempat limbah");
        }
    }
}
