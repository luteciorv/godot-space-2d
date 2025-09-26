using Godot;

namespace firstgame.scripts;

public partial class Mob : RigidBody2D
{
	public override void _Ready()
	{
		var animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		string[] mobTypes = animatedSprite.SpriteFrames.GetAnimationNames();
		animatedSprite.Play(mobTypes[GD.Randi() % mobTypes.Length]);
	}	

	private void OnExitScreen()
	{
		QueueFree();
	}
}
