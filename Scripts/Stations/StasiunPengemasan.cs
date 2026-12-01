using Godot;

/// <summary>
/// StasiunPengemasan — menyediakan kemasan/box kosong untuk menggabungkan produk dairy.
/// Mirip dengan PlatesCounter di Kitchen Chaos (Unity).
/// </summary>
public partial class StasiunPengemasan : BaseStation
{
    [Export] private DairyObjectSO _paketDairySO;
    [Export] private float _spawnInterval = 4f;
    [Export] private int _maxPakets = 4;

    private float _spawnTimer;
    private int _paketCount;
    private Label3D _countLabel;

    public override void _Ready()
    {
        base._Ready();

        if (_paketDairySO == null)
        {
            _paketDairySO = GD.Load<DairyObjectSO>("res://Resources/DairyObjects/PaketDairy.tres");
        }

        _countLabel = GetNodeOrNull<Label3D>("CountLabel");
        // Mulai dengan 2 kemasan tersedia
        _paketCount = 2;
        UpdateCountVisual();
    }

    public override void _Process(double delta)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGamePlaying()) return;

        if (_paketCount < _maxPakets)
        {
            _spawnTimer += (float)delta;
            if (_spawnTimer >= _spawnInterval)
            {
                _spawnTimer = 0f;
                _paketCount++;
                UpdateCountVisual();
            }
        }
    }

    /// <summary>
    /// Interact (tombol E):
    /// - Jika player kosong dan ada paket tersedia → berikan paket kosong ke player.
    /// - Jika player bawa produk jadi (Susu Segar/Yogurt/Keju) dan ada paket tersedia →
    ///   langsung kemas produk tersebut ke dalam paket di tangan player!
    /// </summary>
    public override void Interact(Player player)
    {
        if (_paketCount <= 0)
        {
            GD.Print("[StasiunPengemasan] Kemasan habis, tunggu sebentar...");
            return;
        }

        if (_paketDairySO == null)
        {
            GD.PrintErr("[StasiunPengemasan] PaketDairy.tres tidak ditemukan!");
            return;
        }

        if (!player.HasDairyObject())
        {
            _paketCount--;
            UpdateCountVisual();
            DairyObject.SpawnDairyObject(_paketDairySO, player);
            GD.Print("[StasiunPengemasan] Player mengambil kemasan kosong");
        }
        else
        {
            // Shortcut: jika player pegang produk jadi, langsung masukkan ke paket baru!
            DairyObject playerItem = player.GetDairyObject();
            if (playerItem is PaketDairy) return; // Sudah pegang paket

            DairyObjectSO itemSO = playerItem.DairyObjectSO;
            int qualityBonus = playerItem.QualityBonus;

            // Spawn paket sementara di station untuk tes validasi
            DairyObject spawned = DairyObject.SpawnDairyObject(_paketDairySO, this);
            if (spawned is PaketDairy paket && paket.TryAddIngredient(itemSO))
            {
                paket.QualityBonus = qualityBonus;
                playerItem.DestroySelf();
                paket.SetDairyObjectParent(player);
                _paketCount--;
                UpdateCountVisual();
                GD.Print($"[StasiunPengemasan] {itemSO.ObjectName} langsung dikemas ke dalam paket!");
            }
            else
            {
                spawned?.DestroySelf();
            }
        }
    }

    private void UpdateCountVisual()
    {
        if (_countLabel != null)
        {
            _countLabel.Text = $"📦 Kemasan ({_paketCount}/{_maxPakets})";
        }
    }
}
