using Godot;

[GlobalClass]
public partial class Item : Resource
{
    [Export] public Texture2D ItemTexture;

    public Item Copy() => new Item() {
            ItemTexture = this.ItemTexture,
        };
    
}