using Godot;

[GlobalClass]
public partial class ItemResource : Resource
{
    [Export] public string Id;
    [Export] public Texture2D ItemTexture;
    [Export] public int MaxStack = 1;
}
