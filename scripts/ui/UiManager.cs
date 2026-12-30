using Godot;
using ItsAllAI.scripts.player;
using ItsAllAI.scripts.ui;

public partial class UiManager : CanvasLayer
{
	[Export] public HotBarUI HotBar;

	public override void _Ready()
	{
		if (HotBar == null)
			HotBar = FindHotBar(this);

		if (GameManager.Instance != null)
		{
			GameManager.Instance.UiManager = this;

			if (GameManager.Instance.PlayerInventory != null)
				BindInventory(GameManager.Instance.PlayerInventory);
		}
	}

	public void BindInventory(Inventory inventory)
	{
		HotBar?.BindInventory(inventory);
	}

	private static HotBarUI FindHotBar(Node root)
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is HotBarUI hotBar)
				return hotBar;

			HotBarUI nested = FindHotBar(child);
			if (nested != null)
				return nested;
		}

		return null;
	}
}
