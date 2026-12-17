using Godot;

namespace Core.DialogueSystem;

[GlobalClass]
public partial class DialogueLine : Resource
{
	[Export] public string text { get; set; } = "";
	
	[ExportGroup("Media")]
	[Export] public Texture2D portrait { get; set; }
	[Export] public AudioStream sound { get; set; } // typing sound
	
	[ExportGroup("Tone modulation")]
	[Export] public float pitchScale { get; set; } = 1.0f;
	[Export] public float speedScale { get; set; } = 1.0f;
	[Export] public float volumeScale { get; set; } = 0.0f;
}
