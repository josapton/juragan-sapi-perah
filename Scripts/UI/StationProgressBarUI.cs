using Godot;

/// <summary>
/// StationProgressBarUI — progress bar 3D yang muncul di atas station saat memproses.
/// Menggunakan dua MeshInstance3D: background bar (gelap) dan fill bar (berwarna).
/// Fill bar di-scale dan di-reposisi untuk efek "mengisi dari kiri".
/// </summary>
public partial class StationProgressBarUI : Node3D
{
    // ========== EXPORTS ==========
    [Export] private MeshInstance3D _barBackground;
    [Export] private MeshInstance3D _barFill;

    [ExportGroup("Colors")]
    [Export] private Color _processingColor = new Color(0.2f, 0.8f, 0.2f, 1f);   // Hijau
    [Export] private Color _warningColor = new Color(1f, 0.6f, 0f, 1f);           // Oranye
    [Export] private Color _burnedColor = new Color(0.9f, 0.15f, 0.15f, 1f);      // Merah

    // ========== PRIVATE ==========
    private float _barWidth = 1.0f;
    private StandardMaterial3D _fillMaterial;

    public override void _Ready()
    {
        _barBackground ??= GetNodeOrNull<MeshInstance3D>("Background");
        _barFill ??= GetNodeOrNull<MeshInstance3D>("Fill");

        // Clone material agar setiap instance punya material sendiri
        if (_barFill != null)
        {
            // Gunakan MaterialOverride (GeometryInstance3D property) — kompatibel semua Godot 4.x
            Material existing = _barFill.MaterialOverride;
            if (existing is StandardMaterial3D existingStd)
            {
                _fillMaterial = (StandardMaterial3D)existingStd.Duplicate();
            }
            else
            {
                _fillMaterial = new StandardMaterial3D();
                _fillMaterial.AlbedoColor = _processingColor;
            }
            _fillMaterial.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
            _barFill.MaterialOverride = _fillMaterial;

            // Ambil lebar bar dari mesh
            if (_barFill.Mesh is BoxMesh boxMesh)
            {
                _barWidth = boxMesh.Size.X;
            }
        }

        Hide();
    }

    /// <summary>
    /// Update progress bar.
    /// progress: 0.0 - 1.0
    /// state: 0=Idle, 1=Processing, 2=Done (warning), 3=Burned
    /// </summary>
    public void UpdateProgress(float progress, int state)
    {
        if (_barFill == null) return;

        Visible = true;

        float clampedProgress = Mathf.Clamp(progress, 0f, 1f);

        // Scale fill bar horizontal
        Vector3 fillScale = _barFill.Scale;
        fillScale.X = Mathf.Max(clampedProgress, 0.001f); // Hindari scale 0
        _barFill.Scale = fillScale;

        // Reposisi agar terlihat mengisi dari kiri ke kanan
        Vector3 fillPos = _barFill.Position;
        fillPos.X = -(_barWidth / 2f) * (1f - clampedProgress);
        _barFill.Position = fillPos;

        // Warna berdasarkan state
        if (_fillMaterial != null)
        {
            _fillMaterial.AlbedoColor = state switch
            {
                1 => _processingColor,                                              // Processing → hijau
                2 => Color.FromHsv(                                                 // Done → gradasi hijau ke oranye
                    Mathf.Lerp(_processingColor.H, _warningColor.H, clampedProgress),
                    1f, 1f),
                3 => _burnedColor,                                                  // Burned → merah
                _ => _processingColor
            };
        }
    }

    /// <summary>Sembunyikan progress bar.</summary>
    public new void Hide()
    {
        Visible = false;
    }

    /// <summary>Tampilkan progress bar.</summary>
    public new void Show()
    {
        Visible = true;
    }
}
