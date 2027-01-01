using Godot;

namespace ItsAllAI.scripts.workstations;

public interface IAcceptable
{
    Texture2D Icon { get; set; } 
    string TableName { get; set; }
    public bool IsLocked();
    public void Pick();
}