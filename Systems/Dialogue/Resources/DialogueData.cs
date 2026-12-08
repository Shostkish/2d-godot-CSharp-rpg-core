using Godot;

[GlobalClass]
public partial class DialogueData : Resource
{
	[Export] public DialogueLine[] lines { get; set; } = [];
}
