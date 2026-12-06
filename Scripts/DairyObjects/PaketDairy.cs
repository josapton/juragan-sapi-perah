using Godot;
using System.Collections.Generic;

/// <summary>
/// PaketDairy — kemasan/box untuk menggabungkan beberapa produk dairy (Susu Segar, Yogurt, Keju).
/// Mirip dengan PlateKitchenObject di Kitchen Chaos (Unity).
/// </summary>
public partial class PaketDairy : DairyObject
{
    [Signal] public delegate void OnIngredientAddedEventHandler(DairyObjectSO dairyObjectSO);

    private readonly List<DairyObjectSO> _contentList = new();
    private Label3D _contentsLabel;

    /// <summary>Daftar produk yang sudah masuk ke dalam paket.</summary>
    public IReadOnlyList<DairyObjectSO> ContentList => _contentList.AsReadOnly();

    public override void _Ready()
    {
        base._Ready();
        _contentsLabel = GetNodeOrNull<Label3D>("ContentsLabel");
        UpdateContentsVisual();
    }

    /// <summary>
    /// Coba tambahkan produk dairy ke dalam paket.
    /// Tidak boleh menambah Susu Mentah, Susu Gosong, Paket lain, atau item duplikat.
    /// </summary>
    public bool TryAddIngredient(DairyObjectSO dairyObjectSO)
    {
        if (dairyObjectSO == null) return false;

        // Hanya produk jadi yang bisa dikemas
        if (!IsValidPackableItem(dairyObjectSO))
        {
            GD.Print($"[PaketDairy] {dairyObjectSO.ObjectName} tidak bisa dikemas (harus diproses dulu)!");
            return false;
        }

        // Cek duplikat (1 jenis item per paket, seperti piring di Kitchen Chaos)
        foreach (var existing in _contentList)
        {
            if (existing.ObjectName == dairyObjectSO.ObjectName)
            {
                GD.Print($"[PaketDairy] {dairyObjectSO.ObjectName} sudah ada di dalam paket!");
                return false;
            }
        }

        _contentList.Add(dairyObjectSO);
        EmitSignal(SignalName.OnIngredientAdded, dairyObjectSO);
        UpdateContentsVisual();
        GD.Print($"[PaketDairy] +1 {dairyObjectSO.ObjectName} dimasukkan ke paket (total {_contentList.Count} item)");
        return true;
    }

    private static bool IsValidPackableItem(DairyObjectSO item)
    {
        return item.ObjectName == "Susu Segar"
            || item.ObjectName == "Yogurt"
            || item.ObjectName == "Keju"
            || item.ObjectName == "Mentega"
            || item.ObjectName == "Es Krim";
    }

    private void UpdateContentsVisual()
    {
        if (_contentsLabel == null) return;

        if (_contentList.Count == 0)
        {
            _contentsLabel.Text = "📦 Kosong";
            return;
        }

        var names = new List<string>();
        foreach (var item in _contentList)
        {
            names.Add(item.ObjectName);
        }
        _contentsLabel.Text = "📦 " + string.Join(" + ", names);
    }
}
