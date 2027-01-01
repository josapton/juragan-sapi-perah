using Godot;

/// <summary>
/// FarmCamera — kamera 3D halus yang mengikuti pergerakan pemain tanpa goyangan, tilt, shake, atau zoom.
/// Menggunakan exponential smoothing (1 - exp(-rate * dt)) agar konsisten di semua frame rate.
/// </summary>
public partial class FarmCamera : Camera3D
{
    [ExportGroup("Follow")]
    [Export] private float _followRate = 10.0f;
    [Export] private float _followStrengthX = 0.45f;
    [Export] private float _followStrengthZ = 0.38f;
    [Export] private float _maxOffsetX = 3.2f;
    [Export] private float _maxOffsetZ = 2.0f;

    [ExportGroup("Idle Drift")]
    [Export] private float _idlePanX = 2.8f;
    [Export] private float _idlePanZ = 1.1f;
    [Export] private float _idleSpeed = 0.28f;

    private Vector3 _basePosition;
    private Vector3 _smoothedOffset = Vector3.Zero;
    private float _idleTime;

    public override void _Ready()
    {
        _basePosition = Position;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (dt <= 0f) return;

        float t = 1f - Mathf.Exp(-_followRate * dt);
        Vector3 targetOffset = Vector3.Zero;

        var state = GameManager.Instance?.CurrentState ?? GameManager.GameState.WaitingToStart;
        if (state == GameManager.GameState.WaitingToStart || state == GameManager.GameState.CountdownToStart)
        {
            _idleTime += dt;
            float ox = Mathf.Sin(_idleTime * _idleSpeed) * _idlePanX;
            float oz = Mathf.Cos(_idleTime * _idleSpeed * 0.72f) * _idlePanZ;
            targetOffset = new Vector3(ox, 0f, oz);
            t = 1f - Mathf.Exp(-2.2f * dt);
        }
        else if (state == GameManager.GameState.GamePlaying && Player.Instance != null)
        {
            Vector3 pPos = Player.Instance.GlobalPosition;
            float offX = Mathf.Clamp(pPos.X * _followStrengthX, -_maxOffsetX, _maxOffsetX);
            float offZ = Mathf.Clamp(pPos.Z * _followStrengthZ, -_maxOffsetZ, _maxOffsetZ);
            targetOffset = new Vector3(offX, 0f, offZ);
        }
        else
        {
            // Saat Paused / Shopping / GameOver, tahan posisi kamera terakhir agar stabil
            targetOffset = _smoothedOffset;
        }

        _smoothedOffset = _smoothedOffset.Lerp(targetOffset, t);
        Position = _basePosition + _smoothedOffset;
    }
}
