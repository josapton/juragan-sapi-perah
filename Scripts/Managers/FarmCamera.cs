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

    private Vector3 _basePosition;
    private Vector3 _smoothedOffset = Vector3.Zero;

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
        if (state == GameManager.GameState.GamePlaying && Player.Instance != null)
        {
            Vector3 pPos = Player.Instance.GlobalPosition;
            float offX = Mathf.Clamp(pPos.X * _followStrengthX, -_maxOffsetX, _maxOffsetX);
            float offZ = Mathf.Clamp(pPos.Z * _followStrengthZ, -_maxOffsetZ, _maxOffsetZ);
            targetOffset = new Vector3(offX, 0f, offZ);
        }

        _smoothedOffset = _smoothedOffset.Lerp(targetOffset, t);
        Position = _basePosition + _smoothedOffset;
    }
}
