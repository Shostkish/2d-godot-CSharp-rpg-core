using Godot;

[GlobalClass]
public partial class DialogueLine : Resource
{
	[Export] public string[] Translations { get; set; } = [];
	[Export] public CompressedTexture2D portrait { get; set; }
	[Export] public ToneModulation tone { get; set; }
}
