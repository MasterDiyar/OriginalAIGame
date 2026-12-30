using Godot;

[GlobalClass]
public partial class WeaponResource : Resource
{
    [Export] public float AttackSpeed = 1f;
    [Export] public float Damage = 10f;
    [Export] public Vector2 PositionOffset = Vector2.Zero;
    [Export] public float AngleOffset = 0f;
    [Export] public PackedScene BulletPrefab;
}
