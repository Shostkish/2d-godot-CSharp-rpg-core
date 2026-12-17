using Godot;
using Core.DialogueSystem;

namespace Core.World;

public partial class Player : CharacterBody2D
{
	[Export] private Sprite2D texture;
	[Export] private CollisionShape2D hitbox;
	[Export] private Camera2D camera;
	[Export] private AudioStreamPlayer Audio;
	private DialogueManager dialogue;
	
	public float speed = 200f;
	public float runSpeed = 300f;
	
	public override void _Ready() {
		dialogue = GetNode<DialogueManager>("/root/Dialogue");
	}
	
	public override void _PhysicsProcess(double delta){
		Vector2 direction = Input.GetVector(
			"A",
			"D",
			"W",
			"S"
		);
		
		if (!dialogue.isInDialogue) {
			if (Input.IsActionPressed("Shift")) Velocity = direction * runSpeed;
			else Velocity = direction * speed;
			MoveAndSlide();
		}
	}
	
	public override void _UnhandledInput(InputEvent @event) {
		if (@event.IsActionPressed("Action")) {
			return;
	}
}

}
