using Godot;
using ItsAllAI.scripts.player;

public partial class GameManager : Node
{
	public Node2D SpawnNode;
	public UiManager UiManager;
	public Inventory PlayerInventory;
	
	public static GameManager Instance;
	
	public override void _Ready()
	{
		if (Instance != null)
		{
			QueueFree();
			return;
		}

		Instance = this;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public Node GetSpawnNode(Node fallback = null)
	{
		if (IsInstanceValid(SpawnNode))
			return SpawnNode;

		return fallback ?? GetTree().CurrentScene;
	}
}
