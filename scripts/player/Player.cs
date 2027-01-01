using System.Collections.Generic;
using Godot;
using ItsAllAI.scripts.units;
using ItsAllAI.scripts.weapons;
using ItsAllAI.scripts.workstations;

namespace ItsAllAI.scripts.player;

public partial class Player : Unit, IHasInventory
{
    [Export] public Sprite2D leftLeg, rightLeg;
    [Export] public float Acceleration = 600f;
    [Export] public float Friction = 800f;
    [Export] public float LegAmplitude = 15f;
    [Export] public float LegStepSpeed = 10f;
    [Export] public Weapon Weapon;
    [Export] public Area2D Searcher;
    public List<IAcceptable> Workstations = []; 

    private Vector2 _leftLegBasePos;
    private Vector2 _rightLegBasePos;
    private float _walkTime;
    
    public Inventory Inventory { get; set; } = new Inventory();

    public override void _Ready()
    {
        base._Ready();

        if (leftLeg != null)
            _leftLegBasePos = leftLeg.Position;
        if (rightLeg != null)
            _rightLegBasePos = rightLeg.Position;

        if (GameManager.Instance != null) {
            GameManager.Instance.PlayerInventory = Inventory;
            GameManager.Instance.UiManager?.BindInventory(Inventory);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector2 moveVec = Input.GetVector("a", "d", "w", "s");
        bool isMovingInput = moveVec.LengthSquared() > 0.001f;

        Vector2 targetVelocity = moveVec * Speed;
        float rate = isMovingInput ? Acceleration : Friction;
        Velocity = Velocity.MoveToward(targetVelocity, rate * dt);

        if (isMovingInput)
            Rotation = moveVec.Angle();

        if (Input.IsActionJustPressed("lm")) {
            Weapon.TryAttack(GlobalPosition.DirectionTo(GetGlobalMousePosition()), this);
        }
        MoveAndSlide();
        UpdateLegs(dt);
    }

    private void UpdateLegs(float dt)
    {
        float currentSpeed = Velocity.Length();
        float speedFactor = Speed > 0f ? Mathf.Clamp(currentSpeed / Speed, 0f, 1f) : 0f;

        if (speedFactor > 0.01f) {
            _walkTime += dt * LegStepSpeed;
            float offset = Mathf.Sin(_walkTime) * LegAmplitude * speedFactor;

            if (leftLeg != null)
                leftLeg.Position = new Vector2(_leftLegBasePos.X, _leftLegBasePos.Y + offset);
            if (rightLeg != null)
                rightLeg.Position = new Vector2(_rightLegBasePos.X, _rightLegBasePos.Y - offset);
        }else {
            _walkTime = 0f;
            float returnWeight = Mathf.Clamp(dt * LegStepSpeed, 0f, 1f);

            if (leftLeg != null)
                leftLeg.Position = leftLeg.Position.Lerp(_leftLegBasePos, returnWeight);
            if (rightLeg != null)
                rightLeg.Position = rightLeg.Position.Lerp(_rightLegBasePos, returnWeight);
        }
    }
}