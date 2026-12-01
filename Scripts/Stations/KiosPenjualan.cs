using Godot;

/// <summary>
/// KiosPenjualan — tempat menjual/mengirim produk dairy untuk memenuhi pesanan.
/// Mirip dengan DeliveryCounter di Kitchen Chaos (Unity).
/// </summary>
public partial class KiosPenjualan : BaseStation
{
    [Export] private NodePath _orderManagerPath;
    private OrderManager _orderManager;

    public override void _Ready()
    {
        base._Ready();

        if (_orderManagerPath != null && !_orderManagerPath.IsEmpty)
        {
            _orderManager = GetNodeOrNull<OrderManager>(_orderManagerPath);
        }
        else
        {
            _orderManager = GetTree().Root.GetNodeOrNull<OrderManager>("GameScene/OrderManager");
        }
    }

    public override void Interact(Player player)
    {
        if (!player.HasDairyObject())
        {
            GD.Print("[KiosPenjualan] Bawa produk dairy ke sini untuk dijual!");
            return;
        }

        DairyObject dairyObject = player.GetDairyObject();

        // Tidak bisa jual Susu Gosong
        if (dairyObject.DairyObjectSO.ObjectName == "Susu Gosong")
        {
            GD.Print("[KiosPenjualan] ❌ Susu Gosong tidak laku! Buang ke Tempat Limbah.");
            return;
        }

        if (_orderManager != null && _orderManager.TryDeliverOrder(dairyObject))
        {
            dairyObject.DestroySelf();
            return;
        }

        // Jual lepas (tanpa pesanan) — 50% harga dasar + bonus kualitas
        int basePrice = dairyObject.DairyObjectSO.BasePrice;
        if (dairyObject.TryGetPaket(out PaketDairy paket))
        {
            basePrice = 0;
            foreach (var item in paket.ContentList)
            {
                basePrice += item.BasePrice;
            }
        }

        int sellPrice = Mathf.Max(1, (basePrice / 2) + dairyObject.QualityBonus);
        GameManager.Instance?.AddMoney(sellPrice);
        SoundManager.Instance?.Play("cash");
        dairyObject.DestroySelf();
        GD.Print($"[KiosPenjualan] 💰 Dijual lepas seharga ${sellPrice}");
    }
}
