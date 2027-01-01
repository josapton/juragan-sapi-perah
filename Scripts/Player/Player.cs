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
    private Node3D _modelRoot;
    private Node3D _leftArmPivot;
    private Node3D _rightArmPivot;
    private Node3D _leftLegPivot;
    private Node3D _rightLegPivot;
    private Node3D _headPivot;
    private Node3D _mulletPivot;
    private float _walkCycle;
    private float _idleTimer;
    private float _interactAnimTimer;
    private float _currentCarryBlend;

    private static readonly string[] LeftArmParts = { "shoulder_l", "arm_l_sleeve", "arm_l_cuff", "hand_l" };
    private static readonly string[] RightArmParts = { "shoulder_r", "arm_r_sleeve", "arm_r_cuff", "hand_r" };
    private static readonly string[] LeftLegParts = { "leg_l", "cuff_l", "boot_shaft_l", "boot_collar_l", "boot_foot_l", "boot_heel_l", "boot_sole_l" };
    private static readonly string[] RightLegParts = { "leg_r", "cuff_r", "boot_shaft_r", "boot_collar_r", "boot_foot_r", "boot_heel_r", "boot_sole_r" };
    private static readonly string[] HeadParts =
    {
        "head", "ear_l", "ear_r", "nose", "eye_l", "eye_r", "brow_l", "brow_r", "mustache",
        "hair_top", "hair_fringe", "side_hair_l", "side_hair_r"
    };
    private static readonly string[] MulletParts = { "mullet_crown", "mullet_mid", "mullet_tips" };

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
        SetupCharacterRig();

        // Connect signals dari GameInput
        _gameInput.OnInteractAction += GameInput_OnInteractAction;
        _gameInput.OnInteractAlternateAction += GameInput_OnInteractAlternateAction;

        GD.Print("[Player] Ready! Controls: WASD=Move, E=Interact, F=Alt Interact");
    }

    public override void _ExitTree()
    {
        if (_gameInput != null)
        {
            _gameInput.OnInteractAction -= GameInput_OnInteractAction;
            _gameInput.OnInteractAlternateAction -= GameInput_OnInteractAlternateAction;
        }
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (IsInputBlocked())
        {
            IsWalking = false;
            UpdateCharacterAnimation(dt);
            return;
        }

        HandleMovement(delta);
        HandleInteractions();
        UpdateCharacterAnimation(dt);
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

        // Smooth rotation menghadap arah gerak
        if (IsWalking)
        {
            float targetAngle = Mathf.Atan2(moveDir.X, moveDir.Z);
            float currentY = Rotation.Y;
            float newY = Mathf.LerpAngle(currentY, targetAngle, (float)delta * _rotateSpeed);
            Rotation = new Vector3(0, newY, 0);
        }
    }

    // ========== PROCEDURAL CHARACTER RIG & ANIMATION ==========

    /// <summary>
    /// Mengelompokkan part mesh terpisah dari player.glb ke pivot sendi (bahu, pinggul, leher, mullet)
    /// agar tangan, kaki, kepala, dan rambut mullet dapat bergerak dinamis saat idle, jalan, bawa barang, & interaksi.
    /// </summary>
    private void SetupCharacterRig()
    {
        if (_playerVisual == null) return;
        _modelRoot = _playerVisual.GetNodeOrNull<Node3D>("Model");
        if (_modelRoot == null) return;

        // Koordinat sudah dikonversi dari Sculta (Z-up, -Y forward) -> Godot (Y-up, +Z forward)
        _leftArmPivot  = CreatePivot("LeftArmPivot",  _modelRoot, new Vector3(-0.27f, 1.288f, -0.015f));
        _rightArmPivot = CreatePivot("RightArmPivot", _modelRoot, new Vector3( 0.27f, 1.288f, -0.015f));
        _leftLegPivot  = CreatePivot("LeftLegPivot",  _modelRoot, new Vector3(-0.15f, 0.80f,  -0.015f));
        _rightLegPivot = CreatePivot("RightLegPivot", _modelRoot, new Vector3( 0.15f, 0.80f,  -0.015f));
        _headPivot     = CreatePivot("HeadPivot",     _modelRoot, new Vector3( 0.00f, 1.38f,  -0.01f));
        _mulletPivot   = CreatePivot("MulletPivot",   _headPivot, new Vector3( 0.00f, 0.22f,  -0.09f));

        ReparentParts(LeftArmParts,  _leftArmPivot);
        ReparentParts(RightArmParts, _rightArmPivot);
        ReparentParts(LeftLegParts,  _leftLegPivot);
        ReparentParts(RightLegParts, _rightLegPivot);
        ReparentParts(HeadParts,     _headPivot);
        ReparentParts(MulletParts,   _mulletPivot);
    }

    private static Node3D CreatePivot(string name, Node3D parent, Vector3 localPos)
    {
        var pivot = new Node3D
        {
            Name = name,
            Position = localPos
        };
        parent.AddChild(pivot);
        return pivot;
    }

    private void ReparentParts(string[] partNames, Node3D targetPivot)
    {
        foreach (string partName in partNames)
        {
            Node3D node = FindNodeByNameRecursive(_modelRoot, partName);
            if (node != null)
            {
                node.Reparent(targetPivot, keepGlobalTransform: true);
            }
        }
    }

    private static Node3D FindNodeByNameRecursive(Node root, string targetName)
    {
        if (root == null) return null;
        if (root is Node3D n3d && string.Equals(root.Name, targetName, System.StringComparison.OrdinalIgnoreCase))
        {
            return n3d;
        }
        foreach (Node child in root.GetChildren())
        {
            var found = FindNodeByNameRecursive(child, targetName);
            if (found != null) return found;
        }
        return null;
    }

    private void TriggerInteractAnimation()
    {
        _interactAnimTimer = 0.24f;
    }

    private void UpdateCharacterAnimation(float dt)
    {
        if (_playerVisual == null) return;

        _idleTimer += dt;
        if (_interactAnimTimer > 0f)
        {
            _interactAnimTimer = Mathf.Max(0f, _interactAnimTimer - dt);
        }

        // Smooth blend pose membawa barang
        float carryTarget = HasDairyObject() ? 1f : 0f;
        _currentCarryBlend = Mathf.Lerp(_currentCarryBlend, carryTarget, 1f - Mathf.Exp(-14f * dt));

        // Rasio kecepatan jalan agar langkah makin cepat saat Sepatu Boot di-upgrade
        float speedFactor = _moveSpeed / 7f;
        if (IsWalking)
        {
            _walkCycle += dt * 11.5f * speedFactor;
        }

        float walkSwing = IsWalking ? Mathf.Sin(_walkCycle) : 0f;
        float absBounce = IsWalking ? Mathf.Abs(Mathf.Sin(_walkCycle)) : 0f;
        float idleBreath = Mathf.Sin(_idleTimer * 2.4f);

        // Interact pulse (0 -> 1 -> 0)
        float interactPulse = _interactAnimTimer > 0f
            ? Mathf.Sin((_interactAnimTimer / 0.24f) * Mathf.Pi)
            : 0f;

        // Torso bounce, forward lean & slight playful roll
        float smooth = 1f - Mathf.Exp(-14f * dt);
        float targetBodyY = IsWalking ? absBounce * 0.085f : idleBreath * 0.015f;
        float targetBodyX = IsWalking ? 0.08f : 0f;
        float targetBodyZ = IsWalking ? walkSwing * 0.045f : 0f;
        targetBodyX += interactPulse * 0.14f;

        _playerVisual.Position = _playerVisual.Position.Lerp(new Vector3(0, targetBodyY, 0), smooth);
        _playerVisual.Rotation = new Vector3(
            Mathf.LerpAngle(_playerVisual.Rotation.X, targetBodyX, smooth),
            0f,
            Mathf.LerpAngle(_playerVisual.Rotation.Z, targetBodyZ, smooth)
        );

        // Ayunan kaki (berlawanan kiri & kanan)
        if (_leftLegPivot != null && _rightLegPivot != null)
        {
            float legTargetL = IsWalking ? walkSwing * 0.62f : 0f;
            float legTargetR = IsWalking ? -walkSwing * 0.62f : 0f;
            _leftLegPivot.Rotation = new Vector3(Mathf.Lerp(_leftLegPivot.Rotation.X, legTargetL, smooth), 0, 0);
            _rightLegPivot.Rotation = new Vector3(Mathf.Lerp(_rightLegPivot.Rotation.X, legTargetR, smooth), 0, 0);
        }

        // Ayunan tangan + pose angkat barang + dorongan interaksi
        if (_leftArmPivot != null && _rightArmPivot != null)
        {
            float freeSwingL = IsWalking ? -walkSwing * 0.58f : idleBreath * 0.03f;
            float freeSwingR = IsWalking ?  walkSwing * 0.58f : -idleBreath * 0.03f;
            float carryAngle = -1.10f + (IsWalking ? absBounce * 0.08f : idleBreath * 0.025f);

            float armTargetLX = Mathf.Lerp(freeSwingL, carryAngle, _currentCarryBlend) - interactPulse * 0.45f;
            float armTargetRX = Mathf.Lerp(freeSwingR, carryAngle, _currentCarryBlend) - interactPulse * 0.65f;
            float armTargetLZ = Mathf.Lerp(IsWalking ? 0.06f : 0.04f, -0.10f, _currentCarryBlend);
            float armTargetRZ = Mathf.Lerp(IsWalking ? -0.06f : -0.04f, 0.10f, _currentCarryBlend);

            _leftArmPivot.Rotation = new Vector3(
                Mathf.Lerp(_leftArmPivot.Rotation.X, armTargetLX, smooth),
                0f,
                Mathf.Lerp(_leftArmPivot.Rotation.Z, armTargetLZ, smooth)
            );
            _rightArmPivot.Rotation = new Vector3(
                Mathf.Lerp(_rightArmPivot.Rotation.X, armTargetRX, smooth),
                0f,
                Mathf.Lerp(_rightArmPivot.Rotation.Z, armTargetRZ, smooth)
            );
        }

        // Gerak kepala halus
        if (_headPivot != null)
        {
            float headX = (IsWalking ? -absBounce * 0.06f : idleBreath * 0.02f) + interactPulse * 0.18f;
            float headZ = IsWalking ? -walkSwing * 0.04f : Mathf.Sin(_idleTimer * 1.2f) * 0.015f;
            _headPivot.Rotation = new Vector3(
                Mathf.Lerp(_headPivot.Rotation.X, headX, smooth),
                0f,
                Mathf.Lerp(_headPivot.Rotation.Z, headZ, smooth)
            );
        }

        // Ayunan mullet tertinggal saat lari (secondary motion!)
        if (_mulletPivot != null)
        {
            float mulletX = IsWalking
                ? 0.16f + Mathf.Sin(_walkCycle - 0.9f) * 0.14f
                : 0.02f + Mathf.Sin(_idleTimer * 2.0f - 0.5f) * 0.03f;
            float mulletZ = IsWalking ? Mathf.Sin(_walkCycle * 0.5f) * 0.06f : 0f;
            _mulletPivot.Rotation = new Vector3(
                Mathf.Lerp(_mulletPivot.Rotation.X, mulletX, smooth),
                0f,
                Mathf.Lerp(_mulletPivot.Rotation.Z, mulletZ, smooth)
            );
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

        TriggerInteractAnimation();
        if (_selectedStation != null)
        {
            _selectedStation.Interact(this);
        }
    }

    /// <summary>Tombol F ditekan — interact alternatif.</summary>
    private void GameInput_OnInteractAlternateAction()
    {
        if (IsInputBlocked()) return;

        TriggerInteractAnimation();
        if (_selectedStation != null)
        {
            _selectedStation.InteractAlternate(this);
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
