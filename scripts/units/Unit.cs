using Godot;

namespace ItsAllAI.scripts.units;

public partial class Unit : CharacterBody2D, IDamagable
{
    [Export] public UnitResource Resource;
    public float Hp { get; set; }
    public float MaxHp { get; set; }
    public float MaxSpeed{get;set;}
    
    public float Speed;
    public float Armor;

    public override void _Ready()
    {
        MaxHp = Resource.MaxHp;
        Armor = Resource.MaxArmor;
        MaxSpeed = Resource.MaxSpeed;
        Speed = MaxSpeed;
        Hp = MaxHp;
    }

    public virtual void Heal(float heal)
    {
        Hp += heal;
        if (Hp > MaxHp)
            Hp = MaxHp;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Velocity.Length() > 100) Velocity = Vector2.Zero;
    }

    public virtual void TakeDamage(float damage)
    {
        Hp -= damage;
        if (Hp <= 0)
            OnDie();
    }

    protected virtual void OnDie()
    {
        QueueFree();
    }
}