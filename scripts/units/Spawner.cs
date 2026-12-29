using Godot;
using System;

public partial class Spawner : Node2D
{
	[Export] public PackedScene prefab;
	[Export] public float SpawnTime = 3;
	[Export] public float Radius = 50;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Spawn()
	{
		
	}
}
