using Godot;

[GlobalClass]
public partial class BulletResource : Resource
{
    [Export] public float BulletSpeed = 400f;
    [Export] public float Lifetime = 2f;
    [Export] public float Pierce = 0.5f;
}
