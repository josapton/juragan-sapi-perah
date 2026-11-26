using Godot;

/// <summary>
/// Interface untuk semua node yang bisa memegang DairyObject.
/// Mirip dengan IKitchenObjectParent di Kitchen Chaos (Unity).
/// Diimplementasi oleh Player dan BaseStation.
/// </summary>
public interface IDairyObjectParent
{
    /// <summary>Posisi di mana DairyObject akan mengikuti (hold point).</summary>
    public Node3D GetDairyObjectFollowPoint();

    /// <summary>Set DairyObject yang sedang dipegang.</summary>
    public void SetDairyObject(DairyObject dairyObject);

    /// <summary>Ambil DairyObject yang sedang dipegang.</summary>
    public DairyObject GetDairyObject();

    /// <summary>Apakah sedang memegang DairyObject?</summary>
    public bool HasDairyObject();

    /// <summary>Kosongkan referensi DairyObject (tanpa destroy).</summary>
    public void ClearDairyObject();
}
