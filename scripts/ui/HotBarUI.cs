using System.Collections.Generic;
using Godot;
using ItsAllAI.scripts.player;

namespace ItsAllAI.scripts.ui;

public partial class HotBarUI : Control
{
    [Export] public ItemBar[] ItemBars;

    private Inventory _inventory;

    public override void _Ready()
    {
        if (ItemBars == null || ItemBars.Length == 0)
        {
            List<ItemBar> found = [];
            CollectItemBars(this, found);
            ItemBars = found.ToArray();
        }

        Refresh();
    }

    public override void _ExitTree()
    {
        if (_inventory != null)
            _inventory.OnChanged -= Refresh;
    }

    public void BindInventory(Inventory inventory)
    {
        if (_inventory != null)
            _inventory.OnChanged -= Refresh;

        _inventory = inventory;

        if (_inventory != null)
            _inventory.OnChanged += Refresh;

        Refresh();
    }

    public void Refresh()
    {
        if (ItemBars == null)
            return;

        for (int i = 0; i < ItemBars.Length; i++)
        {
            Item item = _inventory != null && i < _inventory.Items.Count
                ? _inventory.Items[i]
                : null;

            ItemBars[i]?.SetItem(item);
        }
    }

    private static void CollectItemBars(Node root, List<ItemBar> result)
    {
        foreach (Node child in root.GetChildren())
        {
            if (child is ItemBar bar)
                result.Add(bar);
            else
                CollectItemBars(child, result);
        }
    }
}