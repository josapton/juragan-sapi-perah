using Godot;
using System.Collections.Generic;

/// <summary>
/// AchievementManager — melacak pencapaian pemain dan memberikan bonus hadiah uang.
/// </summary>
public static class AchievementManager
{
    public class AchievementInfo
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public int Reward { get; }

        public AchievementInfo(string id, string title, string description, int reward)
        {
            Id = id;
            Title = title;
            Description = description;
            Reward = reward;
        }
    }

    public static readonly AchievementInfo[] AllAchievements =
    {
        new("first_milk", "🥇 Tetes Pertama", "Perah susu dari kandang sapi pertama kali", 25),
        new("first_care", "🧼 Sayang Sapi", "Rawat & bersihkan sapi dengan tombol F", 30),
        new("first_delivery", "📦 Pengiriman Pertama", "Berhasil memenuhi 1 pesanan pelanggan", 50),
        new("deliveries_10", "🚚 Kurir Andal", "Berhasil memenuhi 10 pesanan pelanggan", 150),
        new("upgrade_first", "🛠️ Modernisasi", "Beli atau upgrade alat/sapi di Toko", 50),
        new("stage_5", "👑 Raja Dairy", "Capai Tahap 5: Raja Dairy", 300),
    };

    private static readonly HashSet<string> _unlocked = new();

    public static IReadOnlyCollection<string> UnlockedIds => _unlocked;

    public static bool IsUnlocked(string id) => _unlocked.Contains(id);

    public static void LoadUnlocked(IEnumerable<string> ids)
    {
        _unlocked.Clear();
        if (ids == null) return;
        foreach (string id in ids)
        {
            _unlocked.Add(id);
        }
    }

    public static void Reset()
    {
        _unlocked.Clear();
    }

    public static void TryUnlock(string id)
    {
        if (_unlocked.Contains(id)) return;

        foreach (var info in AllAchievements)
        {
            if (info.Id == id)
            {
                _unlocked.Add(id);
                GD.Print($"[AchievementManager] 🏆 UNLOCKED: {info.Title} (+${info.Reward})");
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ShowNotification($"🏆 {info.Title} (+${info.Reward})!");
                    GameManager.Instance.AddMoney(info.Reward);
                }
                SoundManager.Instance?.Play("upgrade");
                return;
            }
        }
    }
}
