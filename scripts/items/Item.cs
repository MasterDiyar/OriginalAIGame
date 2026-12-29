using Godot;

[GlobalClass]
public partial class Item : Resource
{
    [Export] public Texture2D ItemTexture;

    public Item Copy()
    {
        var a = new Item()
        {
            ItemTexture = this.ItemTexture,
        };
        return a;
    }
}