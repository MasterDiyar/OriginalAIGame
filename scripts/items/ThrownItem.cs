using Godot;

namespace ItsAllAI.scripts.items;

public partial class ThrownItem : Area2D
{
    [Export] public Item Item;
    [Export] public Sprite2D Sprite;
    public override void _Ready()
    {
        if (Item == null)
            return;

        Item = Item.Copy();
        if (Sprite != null)
            Sprite.Texture = Item.ItemTexture;
    }
}