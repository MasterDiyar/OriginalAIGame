using Godot;

public partial class ItemBar : Button
{
	[Export] private Label _counter;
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
		_counter.Text = item != null && item.Count > 1 ? item.Count.ToString() : string.Empty;
	}
}
