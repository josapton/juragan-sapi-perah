using Godot;

/// <summary>
/// Player — karakter utama yang dikendalikan pemain.
/// Mirip dengan Player di Kitchen Chaos (Unity).
/// Menggunakan CharacterBody3D untuk movement + collision.
/// Implements IDairyObjectParent agar bisa memegang DairyObject.
/// </summary>
public partial class Player : CharacterBody3D, IDairyObjectParent, IUpgradeable
{
    // ========== SINGLETON ==========
    /// <summary>Static instance — mirip singleton pattern di Unity.</summary>
    public static Player Instance { get; private set; }

    // ========== SIGNALS ==========
    [Signal] public delegate void OnPickedSomethingEventHandler();
    [Signal] public delegate void OnSelectedStationChangedEventHandler(BaseStation selectedStation);

    // ========== EXPORTS (mirip [SerializeField] di Unity) ==========
    [ExportGroup("Movement")]
    [Export] private float _moveSpeed = 7f;
    [Export] private float _rotateSpeed = 10f;

    [ExportGroup("Interaction")]
    [Export] private float _interactDistance = 2f;

    // ========== PRIVATE FIELDS ==========
    private GameInput _gameInput;
    private Node3D _dairyObjectHoldPoint;
    private DairyObject _dairyObject;
    private BaseStation _selectedStation;
    private Vector3 _lastInteractDir = Vector3.Forward;
    private int _upgradeLevel = 1;
    private Node3D _playerVisual;
    private float _walkBobTimer;

    /// <summary>Apakah player sedang berjalan? (untuk animasi)</summary>
    public bool IsWalking { get; private set; }
    public int UpgradeLevel => _upgradeLevel;
    public int MaxUpgradeLevel => 3;

    // ========== LIFECYCLE ==========

    public override void _Ready()
    {
        Instance = this;

        // Ambil referensi child nodes
        _gameInput = GetNode<GameInput>("GameInput");
        _dairyObjectHoldPoint = GetNode<Node3D>("DairyObjectHoldPoint");
        _playerVisual = GetNodeOrNull<Node3D>("PlayerVisual");

        // Connect signals dari GameInput
        _gameInput.OnInteractAction += GameInput_OnInteractAction;
        _gameInput.OnInteractAlternateAction += GameInput_OnInteractAlternateAction;

        GD.Print("[Player] Ready! Controls: WASD=Move, E=Interact, F=Alt Interact");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsInputBlocked())
        {
            IsWalking = false;
            return;
        }

        HandleMovement(delta);
        HandleInteractions();
    }

    private static bool IsInputBlocked()
    {
        if (GameManager.Instance == null) return false;
        var s = GameManager.Instance.CurrentState;
        return s == GameManager.GameState.GameOver
            || s == GameManager.GameState.Shopping
            || s == GameManager.GameState.Paused;
    }

    // ========== MOVEMENT ==========

    /// <summary>
    /// Gerakan player dengan WASD/Arrow Keys.
    /// Mirip dengan HandleMovement() di Kitchen Chaos.
    /// </summary>
    private void HandleMovement(double delta)
    {
        Vector2 inputVector = _gameInput.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.X, 0, inputVector.Y);

        // Set velocity dan gerakkan — mirip CharacterController.Move() di Unity
        Velocity = moveDir * _moveSpeed;
        MoveAndSlide();

        // Tracking state jalan (untuk animasi nanti)
        IsWalking = moveDir != Vector3.Zero;

        // Smooth rotation menghadap arah gerak + animasi jalan
        if (IsWalking)
        {
            float targetAngle = Mathf.Atan2(moveDir.X, moveDir.Z);
            float currentY = Rotation.Y;
            float newY = Mathf.LerpAngle(currentY, targetAngle, (float)delta * _rotateSpeed);
            Rotation = new Vector3(0, newY, 0);

            if (_playerVisual != null)
            {
                _walkBobTimer += (float)delta * 14f;
                _playerVisual.Position = new Vector3(0, Mathf.Abs(Mathf.Sin(_walkBobTimer)) * 0.08f, 0);
            }
        }
        else if (_playerVisual != null)
        {
            _walkBobTimer = 0f;
            _playerVisual.Position = _playerVisual.Position.Lerp(Vector3.Zero, (float)delta * 12f);
        }
    }

    // ========== INTERACTION SYSTEM ==========

    /// <summary>
    /// Deteksi station di depan player menggunakan Physics Raycast.
    /// Arah raycast mengikuti arah gerak terakhir (mirip Kitchen Chaos).
    /// </summary>
    private void HandleInteractions()
    {
        Vector2 inputVector = _gameInput.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.X, 0, inputVector.Y);

        // Update arah interaksi hanya saat bergerak
        if (moveDir != Vector3.Zero)
        {
            _lastInteractDir = moveDir;
        }

        // Raycast dari posisi player ke arah depan
        var spaceState = GetWorld3D().DirectSpaceState;
        Vector3 origin = GlobalPosition + Vector3.Up * 0.5f;
        Vector3 end = origin + _lastInteractDir * _interactDistance;

        var query = PhysicsRayQueryParameters3D.Create(origin, end);
        query.CollisionMask = 4; // Layer 3: Stations
        query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

        var result = spaceState.IntersectRay(query);

        if (result.Count > 0)
        {
            GodotObject collider = result["collider"].AsGodotObject();
            if (collider is BaseStation station)
            {
                if (station != _selectedStation)
                {
                    SetSelectedStation(station);
                }
                return;
            }
        }

        // Tidak ada station terdeteksi
        if (_selectedStation != null)
        {
            SetSelectedStation(null);
        }
    }

    /// <summary>Tombol E ditekan — interact dengan station yang dipilih.</summary>
    private void GameInput_OnInteractAction()
    {
        if (IsInputBlocked()) return;

        if (_selectedStation != null)
        {
            _selectedStation.Interact(this);
            FarmCamera.Instance?.PulseInteractZoom();
        }
    }

    /// <summary>Tombol F ditekan — interact alternatif.</summary>
    private void GameInput_OnInteractAlternateAction()
    {
        if (IsInputBlocked()) return;

        if (_selectedStation != null)
        {
            _selectedStation.InteractAlternate(this);
            FarmCamera.Instance?.PulseInteractZoom();
        }
    }

    /// <summary>Update station yang dipilih dan emit signal untuk visual.</summary>
    private void SetSelectedStation(BaseStation station)
    {
        _selectedStation = station;
        EmitSignal(SignalName.OnSelectedStationChanged, station);
    }

    // ========== IDairyObjectParent IMPLEMENTATION ==========

    public Node3D GetDairyObjectFollowPoint()
    {
        return _dairyObjectHoldPoint;
    }

    public void SetDairyObject(DairyObject dairyObject)
    {
        _dairyObject = dairyObject;
        if (dairyObject != null)
        {
            EmitSignal(SignalName.OnPickedSomething);
            SoundManager.Instance?.Play("pickup");
        }
    }

    public DairyObject GetDairyObject() => _dairyObject;
    public bool HasDairyObject() => _dairyObject != null;
    public void ClearDairyObject()
    {
        _dairyObject = null;
        SoundManager.Instance?.Play("drop");
    }

    // ========== IUpgradeable IMPLEMENTATION ==========

    public string GetUpgradeTitle() => $"Sepatu Boot Juragan (Lv.{_upgradeLevel})";

    public string GetUpgradeDescription() => _upgradeLevel switch
    {
        1 => "Kecepatan lari +25% (9 m/s)",
        2 => "Kecepatan lari +55% (11 m/s)",
        _ => "Kecepatan Maksimal (MAX)"
    };

    public int GetUpgradeCost() => _upgradeLevel switch
    {
        1 => 60,
        2 => 150,
        _ => 0
    };

    public bool IsMaxLevel() => _upgradeLevel >= MaxUpgradeLevel;

    public bool TryUpgrade()
    {
        if (IsMaxLevel() || GameManager.Instance == null) return false;

        int cost = GetUpgradeCost();
        if (GameManager.Instance.SpendMoney(cost))
        {
            SetUpgradeLevel(_upgradeLevel + 1);
            SoundManager.Instance?.Play("upgrade");
            GD.Print($"[Player] Sepatu Boot upgraded ke Lv.{_upgradeLevel}! MoveSpeed = {_moveSpeed}");
            return true;
        }
        return false;
    }

    public void SetUpgradeLevel(int level)
    {
        _upgradeLevel = Mathf.Clamp(level, 1, MaxUpgradeLevel);
        _moveSpeed = _upgradeLevel switch
        {
            2 => 9f,
            3 => 11f,
            _ => 7f
        };
    }
}
