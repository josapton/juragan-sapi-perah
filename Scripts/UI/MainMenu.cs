using Godot;

/// <summary>
/// MainMenu — layar pembuka game Juragan Sapi Perah.
/// </summary>
public partial class MainMenu : Control
{
    private const string GameScenePath = "res://Scenes/Main/GameScene.tscn";

    private Label _saveInfoLabel;
    private Button _playButton;
    private Button _newGameButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _saveInfoLabel = FindChild("SaveInfoLabel", true, false) as Label;
        _playButton = FindChild("PlayButton", true, false) as Button;
        _newGameButton = FindChild("NewGameButton", true, false) as Button;
        _quitButton = FindChild("QuitButton", true, false) as Button;

        if (_playButton != null) _playButton.Pressed += OnPlayPressed;
        if (_newGameButton != null) _newGameButton.Pressed += OnNewGamePressed;
        if (_quitButton != null) _quitButton.Pressed += OnQuitPressed;

        RefreshSaveInfo();
    }

    private void RefreshSaveInfo()
    {
        var data = SaveManager.LoadGame();
        if (data != null)
        {
            if (_saveInfoLabel != null)
            {
                _saveInfoLabel.Text = $"💾 Progress Tersimpan: 💰 ${data.Money} | 🏆 Tahap {data.CurrentStage} | 📦 {data.SuccessfulDeliveries} Pengiriman";
                _saveInfoLabel.Visible = true;
            }
            if (_playButton != null) _playButton.Text = "▶️ Lanjutkan Peternakan";
            if (_newGameButton != null) _newGameButton.Visible = true;
        }
        else
        {
            if (_saveInfoLabel != null)
            {
                _saveInfoLabel.Text = "🌱 Mulai peternakan sapi perah pertamamu!";
                _saveInfoLabel.Visible = true;
            }
            if (_playButton != null) _playButton.Text = "▶️ Mulai Bermain";
            if (_newGameButton != null) _newGameButton.Visible = false;
        }
    }

    private void OnPlayPressed()
    {
        GetTree().ChangeSceneToFile(GameScenePath);
    }

    private void OnNewGamePressed()
    {
        SaveManager.DeleteSave();
        AchievementManager.Reset();
        GetTree().ChangeSceneToFile(GameScenePath);
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
