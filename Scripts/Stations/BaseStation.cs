using Godot;

/// <summary>
/// BaseStation — kelas dasar untuk semua station di peternakan.
/// Mirip dengan BaseCounter di Kitchen Chaos (Unity).
/// Setiap station (meja kerja, mesin pasteurisasi, dll) extends dari sini.
/// </summary>
public partial class BaseStation : StaticBody3D, IDairyObjectParent
{
    // ========== SIGNALS ==========
    [Signal] public delegate void OnDairyObjectChangedEventHandler();

    // ========== EXPORTS ==========

    /// <summary>Titik di mana DairyObject akan diletakkan di atas station.</summary>
    [Export] private Node3D _dairyObjectHoldPoint;

    // ========== PRIVATE FIELDS ==========
    private DairyObject _dairyObject;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        // Auto-discover DairyObjectHoldPoint jika belum di-assign di Inspector
        if (_dairyObjectHoldPoint == null)
        {
            _dairyObjectHoldPoint = GetNodeOrNull<Node3D>("DairyObjectHoldPoint");
            if (_dairyObjectHoldPoint == null)
            {
                // Buat hold point otomatis di atas station
                _dairyObjectHoldPoint = new Node3D();
                _dairyObjectHoldPoint.Name = "DairyObjectHoldPoint";
                _dairyObjectHoldPoint.Position = new Vector3(0, 1.1f, 0);
                AddChild(_dairyObjectHoldPoint);
                GD.Print($"[{Name}] Auto-created DairyObjectHoldPoint");
            }
        }
    }

    // ========== VIRTUAL METHODS (override di subclass) ==========

    /// <summary>
    /// Interaksi utama (tombol E).
    /// Override di subclass untuk behavior spesifik.
    /// Mirip dengan Interact() di Kitchen Chaos.
    /// </summary>
    public virtual void Interact(Player player)
    {
        GD.Print($"[{GetType().Name}] Interact - base (no implementation)");
    }

    /// <summary>
    /// Interaksi alternatif (tombol F).
    /// Override di subclass untuk behavior spesifik.
    /// Misalnya: memulai proses pemerahan, fermentasi, dll.
    /// </summary>
    public virtual void InteractAlternate(Player player)
    {
        GD.Print($"[{GetType().Name}] InteractAlternate - base (no implementation)");
    }

    // ========== IDairyObjectParent IMPLEMENTATION ==========

    public Node3D GetDairyObjectFollowPoint()
    {
        return _dairyObjectHoldPoint;
    }

    public void SetDairyObject(DairyObject dairyObject)
    {
        _dairyObject = dairyObject;
        EmitSignal(SignalName.OnDairyObjectChanged);
    }

    public DairyObject GetDairyObject()
    {
        return _dairyObject;
    }

    public bool HasDairyObject()
    {
        return _dairyObject != null;
    }

    public void ClearDairyObject()
    {
        _dairyObject = null;
        EmitSignal(SignalName.OnDairyObjectChanged);
    }
}
