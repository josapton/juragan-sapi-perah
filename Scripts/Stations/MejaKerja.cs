using Godot;

/// <summary>
/// MejaKerja — meja kosong untuk meletakkan, mengambil, dan mengemas DairyObject.
/// Mirip dengan ClearCounter di Kitchen Chaos (Unity).
/// </summary>
public partial class MejaKerja : BaseStation
{
    /// <summary>
    /// Interaksi utama (tombol E):
    /// - Meja kosong + player pegang barang → taruh di meja
    /// - Meja ada barang + player kosong → ambil dari meja
    /// - Meja ada PaketDairy + player pegang produk → masukkan produk ke paket di meja
    /// - Meja ada produk + player pegang PaketDairy → masukkan produk ke paket di tangan player
    /// - Selain itu → tukar barang
    /// </summary>
    public override void Interact(Player player)
    {
        if (!HasDairyObject())
        {
            if (player.HasDairyObject())
            {
                player.GetDairyObject().SetDairyObjectParent(this);
                GD.Print("[MejaKerja] Player menaruh barang di meja");
            }
        }
        else
        {
            if (!player.HasDairyObject())
            {
                GetDairyObject().SetDairyObjectParent(player);
                GD.Print("[MejaKerja] Player mengambil barang dari meja");
                return;
            }

            // Kedua-duanya punya barang — cek apakah salah satunya PaketDairy
            DairyObject playerObj = player.GetDairyObject();
            DairyObject stationObj = GetDairyObject();

            if (playerObj.TryGetPaket(out PaketDairy playerPaket))
            {
                // Player pegang paket, meja pegang produk
                if (playerPaket.TryAddIngredient(stationObj.DairyObjectSO))
                {
                    playerPaket.QualityBonus += stationObj.QualityBonus;
                    stationObj.DestroySelf();
                }
            }
            else if (stationObj.TryGetPaket(out PaketDairy stationPaket))
            {
                // Meja pegang paket, player pegang produk
                if (stationPaket.TryAddIngredient(playerObj.DairyObjectSO))
                {
                    stationPaket.QualityBonus += playerObj.QualityBonus;
                    playerObj.DestroySelf();
                }
            }
            else
            {
                // Tukar barang biasa (harus clear parent dulu)
                // Reparent stationObj ke player, lalu playerObj ke station
                stationObj.SetDairyObjectParent(player);
                playerObj.SetDairyObjectParent(this);
                GD.Print("[MejaKerja] Barang ditukar antara player dan meja");
            }
        }
    }
}
