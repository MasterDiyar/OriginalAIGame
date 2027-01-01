using Godot;

namespace ItsAllAI.scripts.workstations;

public partial class Table : StaticBody2D, IAcceptable
{
    [Export] public Texture2D Icon { get; set; }
    [Export] public string TableName { get; set; }
    public bool IsLocked()
    {
        return false;
    }

    public void Pick()
    {
        
    }
}