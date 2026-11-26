using Godot;

/// <summary>
/// MejaKerja — meja kosong untuk meletakkan dan mengambil DairyObject.
/// Mirip dengan ClearCounter di Kitchen Chaos (Unity).
/// Mekanik: Pick up / Drop objek.
/// </summary>
public partial class MejaKerja : BaseStation
{
    /// <summary>DairyObjectSO yang akan di-spawn saat interact (opsional, untuk testing).</summary>
    [Export] private DairyObjectSO _testDairyObjectSO;

    /// <summary>
    /// Interaksi utama (tombol E):
    /// - Jika player pegang barang DAN meja kosong → taruh di meja
    /// - Jika player kosong DAN meja ada barang → ambil dari meja
    /// - Jika player pegang barang DAN meja ada barang → tukar
    /// Mirip dengan ClearCounter.Interact() di Kitchen Chaos.
    /// </summary>
    public override void Interact(Player player)
    {
        if (!HasDairyObject())
        {
            // Meja kosong
            if (player.HasDairyObject())
            {
                // Player punya barang → taruh di meja
                player.GetDairyObject().SetDairyObjectParent(this);
                GD.Print("[MejaKerja] Player menaruh barang di meja");
            }
            else
            {
                // Kedua-duanya kosong, tidak ada aksi
                GD.Print("[MejaKerja] Meja dan player sama-sama kosong");
            }
        }
        else
        {
            // Meja ada barang
            if (player.HasDairyObject())
            {
                // Player juga punya barang → tukar!
                DairyObject playerObject = player.GetDairyObject();
                DairyObject stationObject = GetDairyObject();

                // Pindahkan barang meja ke player dulu (via temporary)
                stationObject.SetDairyObjectParent(player);
                playerObject.SetDairyObjectParent(this);

                GD.Print("[MejaKerja] Barang ditukar antara player dan meja");
            }
            else
            {
                // Player kosong → ambil dari meja
                GetDairyObject().SetDairyObjectParent(player);
                GD.Print("[MejaKerja] Player mengambil barang dari meja");
            }
        }
    }
}
