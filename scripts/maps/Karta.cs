using Godot;
using System;

public partial class Karta : Node2D
{
	
	public override void _Ready()
	{
		GameManager.Instance.SpawnNode = this;
	}
}
