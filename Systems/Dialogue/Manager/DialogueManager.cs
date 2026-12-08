using Godot;
using System;
using System.Threading.Tasks;

namespace Core;

public partial class DialogueManager : CanvasLayer
{
	[Export] public DialogueUI UI;
	[Export] public TextureRect UIportrait;
	[Export] public AudioStreamPlayer AudioPlayer;
	
	public async Task StartDialogue(DialogueData dialogue) 
	{
		UI.ShowDialogue();
		string result;
		
		foreach (DialogueLine line in dialogue.lines) {
			
			if (line.portrait != null) UIportrait.Texture = line.portrait;
			if (line.sound != null) AudioPlayer.Stream = line.sound;
			
			if (line.translations.Length != 0) result = line.translations[0];
			else result = "No text";
			
			await UI.TypeText(result, 
			line.speedScale,
			line.pitchScale, 
			line.volumeScale);
		}
		UI.HideDialogue();
		return;
	} 
}
