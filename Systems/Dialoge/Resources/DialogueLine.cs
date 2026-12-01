using Godot;

[GlobalClass]
public partial class DialogueLine : Resource
{
	[Export] public string[] translations { get; set; } = [];
	[Export] public CompressedTexture2D portrait { get; set; }
	[Export] public ToneModulation tone { get; set; }
}
