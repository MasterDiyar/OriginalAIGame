using System.Collections.Generic;
using Godot;
using ItsAllAI.scripts.units;

public partial class Spawner : Node2D
{
	[Export] public PackedScene prefab;
	[Export] public float SpawnTime = 3f;
	[Export] public int SpawnCount = 1;
	[Export] public float Radius = 50f;
	[Export] public int MaxSpawned = 10;

	private float _timer;
	private List<Unit> _spawned = [];

	public override void _Process(double delta)
	{
		if (prefab == null || SpawnTime <= 0f || SpawnCount <= 0 || MaxSpawned <= 0)
			return;

		_timer += (float)delta;
		if (_timer >= SpawnTime) {
			_timer = 0f;
			Spawn();
		}
	}

	public void Spawn(Node2D spawnNode = null)
	{
		if (prefab == null) {
			GD.PushWarning($"Spawner '{Name}': prefab is not assigned.");
			return;
		}

		_spawned.RemoveAll(u => !IsInstanceValid(u) || u.IsQueuedForDeletion());

		int toSpawn = Mathf.Min(SpawnCount, MaxSpawned - _spawned.Count);
		if (toSpawn <= 0)
			return;

		Node parent = spawnNode
			?? GameManager.Instance?.GetSpawnNode(GetParent() ?? this)
			?? GetTree().CurrentScene
			?? GetParent()
			?? this;

		for (int i = 0; i < toSpawn; i++) {
			Node instance = prefab.Instantiate();
			if (instance is not Unit unit) {
				GD.PushError($"Spawner '{Name}': prefab root must inherit from Unit.");
				instance.QueueFree();
				return;
			}

			parent.AddChild(unit);
			unit.GlobalPosition = GlobalPosition + GetRandomPositionInRadius();
			_spawned.Add(unit);
		}
	}

	private Vector2 GetRandomPositionInRadius()
	{
		float angle = (float)GD.RandRange(0.0, Mathf.Tau);
		float distance = Mathf.Sqrt(GD.Randf()) * Radius;
		return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
	}
}
