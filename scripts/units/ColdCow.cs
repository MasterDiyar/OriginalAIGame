using Godot;

namespace ItsAllAI.scripts.units;

public partial class ColdCow : Animals
{
    public const string GroupName = "cold_cows";

    [Export] public float AlertRadius = 300f;
    [Export] public float FleeDistance = 200f;

    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
    }

    public override void TakeDamage(float damage)
    {
        AlertNearbyCows();
        base.TakeDamage(damage);
    }

    public void FleeFrom(Vector2 dangerPosition)
    {
        MoveTimer = 0f;

        Vector2 direction = GlobalPosition - dangerPosition;
        if (direction.LengthSquared() < 0.0001f)
        {
            float angle = (float)GD.RandRange(0.0, Mathf.Tau);
            direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
        else
        {
            direction = direction.Normalized();
        }

        TargetPosition = GlobalPosition + direction * FleeDistance;
        HasTarget = true;
    }

    private void AlertNearbyCows()
    {
        float radiusSq = AlertRadius * AlertRadius;
        Vector2 origin = GlobalPosition;

        foreach (Node node in GetTree().GetNodesInGroup(GroupName))
        {
            if (node == this || node is not ColdCow cow)
                continue;

            if (cow.GlobalPosition.DistanceSquaredTo(origin) <= radiusSq)
                cow.FleeFrom(origin);
        }
    }
}
