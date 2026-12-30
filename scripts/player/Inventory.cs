using System;
using System.Collections.Generic;
using Godot;

namespace ItsAllAI.scripts.player;

public class Inventory
{
    public List<Item> Items = [];
    public int Capacity { get; }

    public event Action OnChanged;

    public Inventory(int capacity = 0)
    {
        Capacity = capacity;
    }

    public bool AddItem(ItemResource resource, int count = 1)
    {
        if (resource == null || count <= 0)
            return false;

        return AddItem(new Item(resource, count));
    }

    public bool AddItem(Item item)
    {
        if (item?.Resource == null || item.Count <= 0)
            return false;
        Item copy = item.Copy();
        bool changed = false;

        if (copy.Resource.MaxStack > 1)
        {
            foreach (Item existing in Items)
            {
                if (existing.Resource != copy.Resource && (string.IsNullOrEmpty(copy.Resource.Id) || existing.Resource?.Id != copy.Resource.Id))
                    continue;

                int space = copy.Resource.MaxStack - existing.Count;
                if (space <= 0)
                    continue;

                int added = Math.Min(space, copy.Count);
                existing.Count += added;
                copy.Count -= added;
                changed = true;

                if (copy.Count <= 0)
                {
                    OnChanged?.Invoke();
                    return true;
                }
            }
        }

        while (copy.Count > 0)
        {
            if (Capacity > 0 && Items.Count >= Capacity)
            {
                if (changed)
                    OnChanged?.Invoke();
                return false;
            }

            int maxStack = Math.Max(1, copy.Resource.MaxStack);
            int stackSize = Math.Min(maxStack, copy.Count);

            Item newStack = copy.Copy();
            newStack.Count = stackSize;
            Items.Add(newStack);
            copy.Count -= stackSize;
            changed = true;
        }

        if (changed)
            OnChanged?.Invoke();

        return true;
    }

    public bool RemoveItem(Item item, int count = 1)
    {
        if (item == null || count <= 0)
            return false;

        int index = Items.IndexOf(item);
        if (index < 0)
            return false;

        item.Count -= count;
        if (item.Count <= 0)
            Items.RemoveAt(index);

        OnChanged?.Invoke();
        return true;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= Items.Count)
            return false;

        Items.RemoveAt(index);
        OnChanged?.Invoke();
        return true;
    }
}
