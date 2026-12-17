using Godot;
using System;

namespace Core.World;

[GlobalClass]
public partial class PlayerSpawner : Node2D
{
	private PackedScene player;

	public override void _Ready()
	{
		player = GD.Load<PackedScene>("res://Systems/World/Player/Player.tscn");
		
		CharacterBody2D playerInstance = player.Instantiate<CharacterBody2D>();
		GetTree().Root.CallDeferred(Node.MethodName.AddChild, playerInstance);
	}
}
