using Godot;
using System;
using System.Threading.Tasks;

namespace Core.DialogueSystem;

public partial class DialogueUI : Node
{
	[Export] private AnimationPlayer Animations;
	[Export] private AudioStreamPlayer Audio;
	[Export] private TextureRect Portrait;
	[Export] private RichTextLabel Text;
	[Export] private Timer _Timer;
	
	public bool skipTyping = false;
	public bool nextDialogue = false;
	
	// data
	private float textShowSpeed = 0.04f;
	private float pitchScale = 1.0f;
	private bool isActive = false;
	
	// spaces in characters between "Beep" sounds
	int beepStep = 2; 
	int currentCharStep = 0;
	
	
	
	public async Task TypeText(string endText, float speed, float pitchScale, float soundScale)
	{
		isActive = true;
		
		// calculates the step for V.R. changing  for each iteration
		double VisibleRatioStep;
		if (endText.Length != 0) VisibleRatioStep = 1.0 / endText.Length;
		else VisibleRatioStep = 1.0;
		
		currentCharStep = 0;
		Audio.PitchScale = pitchScale;
		Audio.VolumeDb = soundScale;
		
		Text.VisibleRatio = 0;
		Text.Text = endText;
		// sets all data ---- ^
		
		
		for (int i = 0; i < endText.Length; i++) {
			
			Text.VisibleRatio += (float)VisibleRatioStep;
			Beep();
			_Timer.Start(0.04 / speed);
			
			// typewriter effect
			await ToSignal(_Timer, Timer.SignalName.Timeout);
			
			
			if (skipTyping == true ) {
				skipTyping = false; 
				nextDialogue = false;
				break;
			}
		}
		
		Text.VisibleRatio = 1;
		
		while (!nextDialogue) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		skipTyping = false;
		nextDialogue = false;
		
		isActive = false;
		return;
	}
	
	public void ShowDialogue()
	{
		Animations.Play("Dialogue_open");
	}
	
	public void HideDialogue()
	{
		Animations.Play("Dialogue_close");
	}
	
	// detects "enter" input
	public override void _UnhandledInput(InputEvent @event) 
	{
		if (!isActive) return;
		
		if (@event.IsActionPressed("ui_accept")) {
			skipTyping = true; 
			nextDialogue = true;
		}
	}
	
	public void Beep() 
	{
	currentCharStep++;
		if (currentCharStep >= beepStep)
		{
			Audio.Play();
			currentCharStep = 0;
		}
	}
}  
