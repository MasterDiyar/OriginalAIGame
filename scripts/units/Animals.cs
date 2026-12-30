using Godot;
using ItsAllAI.scripts.items;

namespace ItsAllAI.scripts.units;

public partial class Animals : Unit
{
    [Export] public float WanderInterval = 5f;
    [Export] public float WanderRadius = 150f;
    [Export] public float ArrivalDistance = 8f;
    [Export] public ItemResource DropItem;
    [Export] public PackedScene ThrownItemPrefab;

    protected float MoveTimer;
    protected Vector2 TargetPosition;
    protected bool HasTarget;

    public override void _Ready()
    {
        base._Ready();
        MoveTimer = WanderInterval > 0f ? (float)GD.RandRange(0.0, WanderInterval) : 0f;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (WanderInterval > 0f)
        {
            MoveTimer += (float)delta;
            if (MoveTimer >= WanderInterval)
            {
                MoveTimer = 0f;
                PickRandomTarget();
            }
        }

        HerdInstinct();
        MoveTowardsTarget();
    }

    public virtual void PickRandomTarget()
    {
        float angle = (float)GD.RandRange(0.0, Mathf.Tau);
        float distance = Mathf.Sqrt(GD.Randf()) * WanderRadius;
        TargetPosition = GlobalPosition + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
        HasTarget = true;
    }

    protected virtual void MoveTowardsTarget()
    {
        if (!HasTarget)
        {
            Velocity = Vector2.Zero;
            return;
        }

        Vector2 toTarget = TargetPosition - GlobalPosition;
        if (toTarget.Length() <= ArrivalDistance)
        {
            HasTarget = false;
            Velocity = Vector2.Zero;
            return;
        }

        Velocity = toTarget.Normalized() * Speed;
        MoveAndSlide();
    }

    protected virtual void HerdInstinct()
    {
    }

    protected override void OnDie()
    {
        SpawnDropItem();
        base.OnDie();
    }

    protected virtual void SpawnDropItem(Node2D spawnNode = null)
    {
        if (DropItem == null || ThrownItemPrefab == null)
            return;

        Node instance = ThrownItemPrefab.Instantiate();
        if (instance is not ThrownItem thrownItem)
        {
            GD.PushError($"Animals '{Name}': ThrownItemPrefab root must inherit from ThrownItem.");
            instance.QueueFree();
            return;
        }

        Node parent = spawnNode
            ?? GameManager.Instance?.GetSpawnNode(GetParent() ?? this)
            ?? GetTree().CurrentScene
            ?? GetParent()
            ?? this;

        thrownItem.ItemResource = DropItem;
        thrownItem.Item = new Item(DropItem);
        thrownItem.Position = parent is Node2D parent2D
            ? parent2D.ToLocal(GlobalPosition)
            : GlobalPosition;

        if (thrownItem.Sprite != null && DropItem.ItemTexture != null)
            thrownItem.Sprite.Texture = DropItem.ItemTexture;

        parent.CallDeferred(Node.MethodName.AddChild, thrownItem);
    }
}
