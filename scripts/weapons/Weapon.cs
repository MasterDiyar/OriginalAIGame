using Godot;

namespace ItsAllAI.scripts.weapons;

public partial class Weapon : Node2D
{
    [Export] public WeaponResource Resource;
    [Export] public PackedScene BulletPrefab;

    private float _cooldown;

    public bool CanAttack => Resource != null && Resource.AttackSpeed > 0f && _cooldown <= 0f;

    public override void _Ready()
    {
        ApplyResourceOffsets();
    }

    public override void _Process(double delta)
    {
        if (_cooldown > 0f)
            _cooldown -= (float)delta;
    }

    public void ApplyResourceOffsets()
    {
        if (Resource == null)
            return;

        Position = Resource.PositionOffset;
        RotationDegrees = Resource.AngleOffset;
    }

    public virtual bool TryAttack(Vector2 direction, Node2D owner = null, Node2D spawnNode = null)
    {
        if (!CanAttack)
            return false;

        _cooldown = 1f / Resource.AttackSpeed;
        Attack(direction, owner, spawnNode);
        return true;
    }

    protected virtual void Attack(Vector2 direction, Node2D owner, Node2D spawnNode = null)
    {
        PackedScene prefab = Resource?.BulletPrefab ?? BulletPrefab;
        if (prefab == null)
        {
            GD.PushWarning($"Weapon '{Name}': BulletPrefab is not assigned.");
            return;
        }

        Node instance = prefab.Instantiate();
        if (instance is not Bullet bullet)
        {
            GD.PushError($"Weapon '{Name}': BulletPrefab root must inherit from Bullet.");
            instance.QueueFree();
            return;
        }

        Vector2 spawnDirection = direction.LengthSquared() > 0.0001f
            ? direction.Normalized()
            : Vector2.Right.Rotated(GlobalRotation);

        Node parent = spawnNode
            ?? GameManager.Instance?.GetSpawnNode(GetParent() ?? this)
            ?? GetTree().CurrentScene
            ?? GetParent()
            ?? this;

        parent.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition;
        bullet.Launch(spawnDirection, Resource?.Damage ?? 0f, owner);
    }
}
