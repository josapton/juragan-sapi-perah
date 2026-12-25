using Godot;

/// <summary>
/// FarmCamera — kamera 3D halus yang mengikuti pergerakan pemain tanpa goyangan, tilt, atau shake,
/// dengan efek zoom-in ringan saat pemain berinteraksi dengan station.
/// Menggunakan exponential smoothing (1 - exp(-rate * dt)) agar konsisten di semua frame rate.
/// </summary>
public partial class FarmCamera : Camera3D
{
    public static FarmCamera Instance { get; private set; }

    [ExportGroup("Follow")]
    [Export] private float _followRate = 10.0f;
    [Export] private float _followStrengthX = 0.45f;
    [Export] private float _followStrengthZ = 0.38f;
    [Export] private float _maxOffsetX = 3.2f;
    [Export] private float _maxOffsetZ = 2.0f;

    [ExportGroup("Interact Zoom")]
    [Export] private float _interactZoomAmount = 2.8f;
    [Export] private float _zoomHoldDuration = 0.28f;
    [Export] private float _zoomRate = 11.0f;

    private Vector3 _basePosition;
    private float _baseFov;
    private Vector3 _smoothedOffset = Vector3.Zero;
    private float _zoomPulseTimer = 0f;

    public override void _Ready()
    {
        Instance = this;
        _basePosition = Position;
        _baseFov = Fov;
    }

    public override void _ExitTree()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Picu zoom-in singkat & halus saat pemain berinteraksi.</summary>
    public void PulseInteractZoom()
    {
        _zoomPulseTimer = _zoomHoldDuration;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (dt <= 0f) return;

        float t = 1f - Mathf.Exp(-_followRate * dt);
        float zoomT = 1f - Mathf.Exp(-_zoomRate * dt);
        Vector3 targetOffset = Vector3.Zero;

        var state = GameManager.Instance?.CurrentState ?? GameManager.GameState.WaitingToStart;
        if (state == GameManager.GameState.GamePlaying && Player.Instance != null)
        {
            Vector3 pPos = Player.Instance.GlobalPosition;
            float offX = Mathf.Clamp(pPos.X * _followStrengthX, -_maxOffsetX, _maxOffsetX);
            float offZ = Mathf.Clamp(pPos.Z * _followStrengthZ, -_maxOffsetZ, _maxOffsetZ);
            targetOffset = new Vector3(offX, 0f, offZ);
        }

        _smoothedOffset = _smoothedOffset.Lerp(targetOffset, t);
        Position = _basePosition + _smoothedOffset;

        if (_zoomPulseTimer > 0f)
        {
            _zoomPulseTimer = Mathf.Max(0f, _zoomPulseTimer - dt);
        }
        float targetFov = _zoomPulseTimer > 0f ? _baseFov - _interactZoomAmount : _baseFov;
        Fov = Mathf.Lerp(Fov, targetFov, zoomT);
    }
}
