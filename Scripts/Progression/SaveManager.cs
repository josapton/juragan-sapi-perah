using Godot;
using System.Collections.Generic;
using System.Text.Json;

/// <summary>
/// SaveManager — menyimpan dan memuat progress pemain (uang, tahap, level upgrade) ke user://savegame.json.
/// </summary>
public static class SaveManager
{
    private const string SavePath = "user://savegame.json";

    public class SaveData
    {
        public int Money { get; set; }
        public int TotalEarnings { get; set; }
        public int CurrentStage { get; set; } = 1;
        public int SuccessfulDeliveries { get; set; }
        public int PlayerSpeedLevel { get; set; } = 1;
        public Dictionary<string, int> StationLevels { get; set; } = new();
        public List<string> UnlockedStations { get; set; } = new();
        public List<string> UnlockedAchievements { get; set; } = new();
    }

    public static void SaveGame(SceneTree tree)
    {
        if (GameManager.Instance == null) return;

        var data = new SaveData
        {
            Money = GameManager.Instance.Money,
            TotalEarnings = GameManager.Instance.TotalEarnings,
            CurrentStage = GameManager.Instance.CurrentStage,
            SuccessfulDeliveries = GameManager.Instance.SuccessfulDeliveries,
            PlayerSpeedLevel = Player.Instance?.UpgradeLevel ?? 1,
            UnlockedAchievements = new List<string>(AchievementManager.UnlockedIds)
        };

        Node stationsNode = tree.Root.GetNodeOrNull("GameScene/Stations");
        if (stationsNode != null)
        {
            foreach (Node child in stationsNode.GetChildren())
            {
                if (child is IUpgradeable upgradeable)
                {
                    data.StationLevels[child.Name] = upgradeable.UpgradeLevel;
                }
                if (child is StasiunPemrosesan sp && sp.IsPurchased)
                {
                    data.UnlockedStations.Add(child.Name);
                }
                else if (child is Kulkas kulkas && kulkas.IsPurchased)
                {
                    data.UnlockedStations.Add(child.Name);
                }
            }
        }

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
        if (file != null)
        {
            file.StoreString(json);
            GD.Print($"[SaveManager] Game saved! (${data.Money}, Tahap {data.CurrentStage})");
        }
    }

    public static SaveData LoadGame()
    {
        if (!FileAccess.FileExists(SavePath)) return null;

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        if (file == null) return null;

        try
        {
            string json = file.GetAsText();
            return JsonSerializer.Deserialize<SaveData>(json);
        }
        catch (System.Exception e)
        {
            GD.PrintErr($"[SaveManager] Gagal load savegame: {e.Message}");
            return null;
        }
    }

    public static void DeleteSave()
    {
        if (FileAccess.FileExists(SavePath))
        {
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SavePath));
            GD.Print("[SaveManager] Save data dihapus.");
        }
    }
}
