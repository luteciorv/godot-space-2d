using Godot;
using System;

namespace Scripts;

public partial class Player : Area2D
{
	[Signal]
	public delegate void HitEventHandler();

	[Export]
	public int Speed { get; set; } = 400;

	public Vector2 ScreenSize;

	private Vector2 _velocity = Vector2.Zero;
	private AnimatedSprite2D _animatedSprite;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Hide();

		ScreenSize = GetViewportRect().Size;
        _animatedSprite = GetNode<AnimatedSprite2D>("Sprite");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
		_velocity = SetPosition();

		Move((float) delta);
		PlayAnimation();
	}

	public void Start(Vector2 position)
	{
		Position = position;
		Show();
		GetNode<CollisionShape2D>("Hitbox").Disabled = false;
	}

	private void Move(float delta)
	{
		if (_velocity.Length() > 0)		
			_velocity = _velocity.Normalized() * Speed;				

		Position += _velocity * delta;
		Position = new Vector2(x: Mathf.Clamp(Position.X, 0, ScreenSize.X), y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y));
	}

	private Vector2 SetPosition()
	{       
		_velocity = Vector2.Zero;

        if (Input.IsActionPressed("move_right"))
            _velocity.X++;

        if (Input.IsActionPressed("move_left"))
            _velocity.X--;

        if (Input.IsActionPressed("move_up"))
            _velocity.Y--;

        if (Input.IsActionPressed("move_down"))
            _velocity.Y++;

		return _velocity;
    }

	private void PlayAnimation()
	{
        if (_velocity.Length() > 0)
            _animatedSprite.Play();
        else
            _animatedSprite.Stop();

		if(_velocity.X != 0)
		{
			_animatedSprite.Animation = "walk";
			_animatedSprite.FlipV = false;
			_animatedSprite.FlipH = _velocity.X < 0;
		}
		else if(_velocity.Y != 0)
		{
			_animatedSprite.Animation = "up";
			_animatedSprite.FlipV = _velocity.Y > 0;
		}
    }

	private void OnBodyEntered(Node2D body)
	{
		Hide();
		EmitSignal(SignalName.Hit);
		GetNode<CollisionShape2D>("Hitbox").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}
}