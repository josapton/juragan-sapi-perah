using Godot;

/// <summary>
/// DairyObject — objek produk dairy yang bisa dipindahkan antar station dan player.
/// Mirip dengan KitchenObject di Kitchen Chaos (Unity).
/// Menggunakan reparenting untuk memindahkan objek antar parent.
/// </summary>
public partial class DairyObject : Node3D
{
    /// <summary>Data resource produk ini (nama, icon, harga).</summary>
    [Export] public DairyObjectSO DairyObjectSO { get; private set; }

    private IDairyObjectParent _dairyObjectParent;

    /// <summary>
    /// Pindahkan DairyObject ke parent baru (player atau station).
    /// Mirip dengan SetKitchenObjectParent() di Kitchen Chaos.
    /// </summary>
    public void SetDairyObjectParent(IDairyObjectParent newParent)
    {
        // Bersihkan referensi dari parent lama
        _dairyObjectParent?.ClearDairyObject();

        // Set parent baru
        _dairyObjectParent = newParent;
        newParent.SetDairyObject(this);

        // Reparent node di scene tree
        Node3D followPoint = newParent.GetDairyObjectFollowPoint();
        if (GetParent() != null)
        {
            GetParent().RemoveChild(this);
        }
        followPoint.AddChild(this);

        // Reset posisi lokal (snap ke hold point)
        Position = Vector3.Zero;
        Rotation = Vector3.Zero;
    }

    /// <summary>Ambil parent saat ini.</summary>
    public IDairyObjectParent GetDairyObjectParent()
    {
        return _dairyObjectParent;
    }

    /// <summary>Hancurkan DairyObject ini (misal: dibuang ke tempat limbah).</summary>
    public void DestroySelf()
    {
        _dairyObjectParent?.ClearDairyObject();
        QueueFree();
    }

    /// <summary>
    /// Factory method — buat DairyObject baru dari DairyObjectSO.
    /// Mirip dengan SpawnKitchenObject() di Kitchen Chaos.
    /// </summary>
    public static DairyObject SpawnDairyObject(DairyObjectSO dairyObjectSO, IDairyObjectParent parent)
    {
        if (dairyObjectSO.Prefab == null)
        {
            GD.PrintErr($"DairyObjectSO '{dairyObjectSO.ObjectName}' tidak punya Prefab!");
            return null;
        }

        DairyObject dairyObject = dairyObjectSO.Prefab.Instantiate<DairyObject>();
        dairyObject.DairyObjectSO = dairyObjectSO;
        dairyObject.SetDairyObjectParent(parent);

        return dairyObject;
    }

    /// <summary>
    /// Cek apakah DairyObject ini sudah punya parent yang memegang.
    /// </summary>
    public bool TryGetPlate(out PlateObject plateObject)
    {
        // TODO: Implementasi nanti di Phase 3 (Stasiun Pengemasan)
        plateObject = null;
        return false;
    }
}

/// <summary>
/// Placeholder class untuk PlateObject — akan diimplementasi di Phase 3.
/// Mirip dengan PlateKitchenObject di Kitchen Chaos.
/// </summary>
public partial class PlateObject : DairyObject
{
    // TODO: Implementasi pengemasan produk dairy
}
