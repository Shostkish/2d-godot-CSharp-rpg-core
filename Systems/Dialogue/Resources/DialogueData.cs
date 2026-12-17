using Godot;

namespace Core.DialogueSystem;

[GlobalClass]
public partial class DialogueData : Resource
{
	[Export] public DialogueLine[] lines { get; set; } = [];
}
