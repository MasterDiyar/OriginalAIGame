using Godot;

public class Item
{
    public ItemResource Resource { get; }
    public int Count { get; set; }
    public Texture2D ItemTexture => Resource?.ItemTexture;

    public Item(ItemResource resource, int count = 1)
    {
        Resource = resource;
        Count = count;
    }

    public virtual Item Copy() => new(Resource, Count);
}
