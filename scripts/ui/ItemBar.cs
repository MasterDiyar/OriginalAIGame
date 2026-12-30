using Godot;

public partial class ItemBar : Button
{
	[Export] private Label counter;
	public Item Item;

	public override void _Ready()
	{
		ExpandIcon = true;
		SetItem(Item);
	}

	public void SetItem(Item item)
	{
		Item = item;
		Icon = item?.ItemTexture;
		counter.Text = item != null && item.Count > 1 ? item.Count.ToString() : string.Empty;
	}
}
