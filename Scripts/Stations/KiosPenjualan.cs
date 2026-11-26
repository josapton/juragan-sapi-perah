using Godot;
using System.Collections.Generic;

/// <summary>
/// KiosPenjualan — tempat menjual/mengirim produk dairy untuk memenuhi pesanan.
/// Mirip dengan DeliveryCounter di Kitchen Chaos (Unity).
/// Player membawa DairyObject ke sini → cek apakah cocok dengan pesanan → jual + dapat uang.
/// </summary>
public partial class KiosPenjualan : BaseStation
{
    /// <summary>Referensi ke OrderManager (assign di editor atau cari otomatis).</summary>
    [Export] private NodePath _orderManagerPath;

    private OrderManager _orderManager;

    public override void _Ready()
    {
        base._Ready();

        // Cari OrderManager
        if (_orderManagerPath != null && !_orderManagerPath.IsEmpty)
        {
            _orderManager = GetNode<OrderManager>(_orderManagerPath);
        }
        else
        {
            // Coba cari sebagai sibling atau di root
            _orderManager = GetTree().Root.GetNodeOrNull<OrderManager>("GameScene/OrderManager");
            if (_orderManager == null)
            {
                _orderManager = GetNodeOrNull<OrderManager>("/root/GameScene/OrderManager");
            }
        }

        if (_orderManager == null)
        {
            GD.PrintErr("[KiosPenjualan] OrderManager tidak ditemukan! Penjualan akan menggunakan harga dasar.");
        }
    }

    /// <summary>
    /// Interact (tombol E):
    /// - Player punya barang → coba jual/kirim
    ///   - Jika ada pesanan yang cocok → fulfill order, dapat reward
    ///   - Jika tidak ada pesanan cocok → jual dengan harga dasar (lebih murah)
    /// </summary>
    public override void Interact(Player player)
    {
        if (player.HasDairyObject())
        {
            DairyObject dairyObject = player.GetDairyObject();

            // Coba fulfill order dulu
            if (_orderManager != null && _orderManager.TryDeliverOrder(dairyObject))
            {
                // Order berhasil di-fulfill! (uang sudah ditambah di OrderManager)
                dairyObject.DestroySelf();
                GD.Print($"[KiosPenjualan] ✅ Pesanan terpenuhi! Produk: {dairyObject.DairyObjectSO.ObjectName}");
            }
            else
            {
                // Tidak ada pesanan cocok → jual dengan harga dasar (50% dari base price)
                int sellPrice = Mathf.Max(1, dairyObject.DairyObjectSO.BasePrice / 2);
                GameManager.Instance.AddMoney(sellPrice);
                dairyObject.DestroySelf();
                GD.Print($"[KiosPenjualan] 💰 Dijual lepas: {dairyObject.DairyObjectSO.ObjectName} seharga ${sellPrice}");
            }
        }
        else
        {
            GD.Print("[KiosPenjualan] Bawa produk dairy ke sini untuk dijual!");
        }
    }
}
