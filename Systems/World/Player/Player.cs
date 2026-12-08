using Godot;

namespace Core;

public partial class Player : CharacterBody2D
{
	[Export] public Sprite2D texture;
	[Export] public CollisionShape2D hitbox;
	[Export] public Camera2D camera;
	[Export] public AudioStreamPlayer Audio;
	
	public bool movementBlocked = false;
	public float Speed = 200f;
	
	public override void _Ready() {
		DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
		Engine.MaxFps = 0;
	}
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector(
			"ui_left",
			"ui_right",
			"ui_up",
			"ui_down"
		);

		Velocity = direction * Speed;
		
		if (movementBlocked == false) {
			MoveAndSlide();
		}
	}
}
