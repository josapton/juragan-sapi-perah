using Godot;

/// <summary>
/// SelectedStationVisual — menampilkan highlight/outline saat station dipilih pemain.
/// Mirip dengan SelectedCounterVisual di Kitchen Chaos (Unity).
/// Attach ke setiap station scene sebagai child node.
/// Auto-discovers parent BaseStation jika export tidak di-set.
/// </summary>
public partial class SelectedStationVisual : Node3D
{
    /// <summary>Referensi ke BaseStation parent yang akan di-highlight.</summary>
    [Export] private BaseStation _station;

    public override void _Ready()
    {
        // Auto-discover: cari BaseStation di parent jika belum di-assign
        if (_station == null)
        {
            Node parent = GetParent();
            while (parent != null)
            {
                if (parent is BaseStation station)
                {
                    _station = station;
                    break;
                }
                parent = parent.GetParent();
            }
        }

        if (_station == null)
        {
            GD.PrintErr($"[SelectedStationVisual] Tidak bisa menemukan BaseStation parent untuk {Name}!");
            return;
        }

        // Default: sembunyikan visual
        Visible = false;

        // Daftarkan listener ke Player signal
        ConnectToPlayer();
    }

    private void ConnectToPlayer()
    {
        if (Player.Instance != null)
        {
            Player.Instance.OnSelectedStationChanged += Player_OnSelectedStationChanged;
        }
        else
        {
            // Player mungkin belum ready, tunggu 1 frame
            CallDeferred(MethodName.DeferredConnectToPlayer);
        }
    }

    private void DeferredConnectToPlayer()
    {
        if (Player.Instance != null)
        {
            Player.Instance.OnSelectedStationChanged += Player_OnSelectedStationChanged;
        }
        else
        {
            GD.PrintErr("[SelectedStationVisual] Player.Instance is null!");
        }
    }

    private void Player_OnSelectedStationChanged(BaseStation selectedStation)
    {
        // Tampilkan visual hanya jika station ini yang dipilih
        Visible = selectedStation == _station;
    }

    public override void _ExitTree()
    {
        // Bersihkan listener saat node dihapus
        if (Player.Instance != null)
        {
            Player.Instance.OnSelectedStationChanged -= Player_OnSelectedStationChanged;
        }
    }
}
