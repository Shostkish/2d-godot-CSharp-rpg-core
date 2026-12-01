using Godot;
using System;
using System.Threading.Tasks;

public partial class DialogueManager : Node
{
	public DialogueUI UI;
	public TextureRect UIportrait;
	
	[Export]
	public Dialogue test;
	// for test
	
	
	//public enum LanguagesData {
		//English,
		//Example
	//}
	// for future translation system
	
	public async override void _Ready() 
	{
		
		UI = GetNode<DialogueUI>("dialougeUI"); 
		UIportrait = GetNode<TextureRect>("Window/Content/Portrait");
		
		await StartDialogue(test); // test
	}
	
	public async Task StartDialogue(Dialogue dialogue) 
	{
		UI.ShowDialogue();
		
		foreach (DialogueLine line in dialogue.Lines) {
			
			if (line.portrait != null) UIportrait.Texture = line.portrait;
			
			if (line.translations.Length != 0) 
			{
				await UI.TypeText(line.translations[0], 
				line.tone.speedScale,
				line.tone.pitchScale, 
				line.tone.volumeScale);
			}
		}
		UI.HideDialogue();
		return;
	} 
}
