using Godot;

/// <summary>
/// MainMenu — Papan Kayu & Spanduk Kios menggantung di atas diorama 3D peternakan cerah penuh.
/// </summary>
public partial class MainMenu : Control
{
    private const string GameScenePath = "res://Scenes/Main/GameScene.tscn";

    private Label _saveMoneyLabel;
    private Label _saveInfoLabel;
    private Control _savePill;
    private Button _playButton;
    private Button _newGameButton;
    private Button _quitButton;
    private Control _hangingPivot;
    private Node3D _cameraPivot;
    private Node3D _cow;
    private float _animTime;

    public override void _Ready()
    {
        _savePill = FindChild("SavePill", true, false) as Control;
        _saveMoneyLabel = FindChild("SaveMoneyLabel", true, false) as Label;
        _saveInfoLabel = FindChild("SaveInfoLabel", true, false) as Label;
        _playButton = FindChild("PlayButton", true, false) as Button;
        _newGameButton = FindChild("NewGameButton", true, false) as Button;
        _quitButton = FindChild("QuitButton", true, false) as Button;
        _hangingPivot = GetNodeOrNull<Control>("TopHangingPivot");
        _cameraPivot = GetNodeOrNull<Node3D>("FarmBackdrop/CameraPivot");
        _cow = GetNodeOrNull<Node3D>("FarmBackdrop/HeroFarm/Cow");

        if (_playButton != null) _playButton.Pressed += OnPlayPressed;
        if (_newGameButton != null) _newGameButton.Pressed += OnNewGamePressed;
        if (_quitButton != null) _quitButton.Pressed += OnQuitPressed;

        RefreshSaveInfo();
        _playButton?.GrabFocus();
    }

    public override void _Process(double delta)
    {
        _animTime += (float)delta;

        // Spanduk papan kayu bergoyang lembut seperti tertiup angin
        if (_hangingPivot != null)
        {
            _hangingPivot.RotationDegrees = Mathf.Sin(_animTime * 1.1f) * 1.4f;
        }

        // Kamera diorama bergoyang/orbit lembut di atas peternakan cerah
        if (_cameraPivot != null)
        {
            _cameraPivot.RotationDegrees = new Vector3(0f, Mathf.Sin(_animTime * 0.24f) * 11f, 0f);
        }

        // Sapi bernapas lembut
        if (_cow != null)
        {
            Vector3 p = _cow.Position;
            p.Y = 0.7f + Mathf.Sin(_animTime * 2.2f) * 0.025f;
            _cow.Position = p;
        }
    }

    private void RefreshSaveInfo()
    {
        var data = SaveManager.LoadGame();
        if (data != null)
        {
            if (_savePill != null) _savePill.Visible = true;
            if (_saveMoneyLabel != null) _saveMoneyLabel.Text = $"${data.Money}";
            if (_saveInfoLabel != null) _saveInfoLabel.Text = $"Tahap {data.CurrentStage}  •  {data.SuccessfulDeliveries} Kiriman";
            if (_playButton != null) _playButton.Text = "LANJUTKAN";
            if (_newGameButton != null) _newGameButton.Visible = true;
        }
        else
        {
            if (_savePill != null) _savePill.Visible = false;
            if (_playButton != null) _playButton.Text = "MULAI MAIN";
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
