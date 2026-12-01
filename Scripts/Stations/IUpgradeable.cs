/// <summary>
/// Interface untuk semua station atau entitas yang bisa di-upgrade di toko.
/// </summary>
public interface IUpgradeable
{
    /// <summary>Level saat ini (mulai dari 1).</summary>
    int UpgradeLevel { get; }

    /// <summary>Level maksimal yang bisa dicapai.</summary>
    int MaxUpgradeLevel { get; }

    /// <summary>Nama tampilan di toko.</summary>
    string GetUpgradeTitle();

    /// <summary>Deskripsi efek upgrade berikutnya.</summary>
    string GetUpgradeDescription();

    /// <summary>Biaya upgrade ke level berikutnya (0 jika sudah max).</summary>
    int GetUpgradeCost();

    /// <summary>Apakah sudah mencapai level maksimal?</summary>
    bool IsMaxLevel();

    /// <summary>Eksekusi upgrade (potong uang via GameManager).</summary>
    bool TryUpgrade();

    /// <summary>Set level langsung (digunakan saat load save data).</summary>
    void SetUpgradeLevel(int level);
}
