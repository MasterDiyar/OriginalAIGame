using Godot;
using ItsAllAI.scripts.units;

namespace ItsAllAI.scripts.weapons;

public partial class Bullet : Area2D
{
    [Export] public BulletResource Resource;
    [Export] public AnimatedSprite2D Sprite;

    public Vector2 Direction { get; private set; } = Vector2.Right;
    public float Damage { get; private set; }
    public Node2D OwnerNode { get; set; }

    private float _speed;
    private float _remainingLifetime;
    private float _pierce;

    public override void _Ready()
    {
        if (Resource != null)
        {
            _speed = Resource.BulletSpeed;
            _remainingLifetime = Resource.Lifetime;
            _pierce = Resource.Pierce;
        }

        BodyEntered += OnBodyEntered;
        AreaEntered += OnAreaEntered;

        if (Sprite != null)
        {
            Sprite.Play();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        GlobalPosition += Direction * _speed * dt;

        _remainingLifetime -= dt;
        if (_remainingLifetime <= 0f)
            QueueFree();
    }

    public void Launch(Vector2 direction, float damage, Node2D owner = null)
    {
        Direction = direction.LengthSquared() > 0.0001f ? direction.Normalized() : Vector2.Right;
        Rotation = Direction.Angle();
        Damage = damage;
        OwnerNode = owner;
    }

    private void OnBodyEntered(Node2D body)
    {
        HandleHit(body);
    }

    private void OnAreaEntered(Area2D area)
    {
        HandleHit(area);
    }

    private void HandleHit(Node node)
    {
        if (node == null || node == this || node == OwnerNode)
            return;

        if (node is IDamagable damagable)
        {
            damagable.TakeDamage(Damage);
            _remainingLifetime -= _pierce;

            if (_remainingLifetime <= 0f)
                QueueFree();
        }
    }
}
