using Godot;
using ItsAllAI.scripts.player;

namespace ItsAllAI.scripts.items;

public partial class ThrownItem : Area2D
{
    [Export] public ItemResource ItemResource;
    [Export] public Sprite2D Sprite;

    public Item Item;

    public override void _Ready()
    {
        if (Item == null && ItemResource != null)
            Item = new Item(ItemResource);

        if (Sprite != null && Item?.ItemTexture != null)
            Sprite.Texture = Item.ItemTexture;
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is IHasInventory inventory)
        {
            inventory.Inventory.AddItem(Item);
            QueueFree();
        }
    }
}