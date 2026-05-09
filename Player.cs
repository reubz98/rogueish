using Godot;
using System;

public partial class Player : Area2D
{

	[Export]
    public int Speed { get; set; } = 40000; // How fast the player will move (pixels/sec).

	[Signal]
	public delegate void HitEventHandler();

    public Vector2 ScreenSize; // Size of the game window.

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero; // The player's movement vector.

		if (Input.IsActionPressed("move_right"))
		{
			velocity.X += 1 * Speed;
		}

		if (Input.IsActionPressed("move_left"))
		{
			velocity.X -= 1 * Speed;
		}

		if (Input.IsActionPressed("move_down"))
		{
			velocity.Y += 1 * Speed;
		}

		if (Input.IsActionPressed("move_up"))
		{
			velocity.Y -= 1 * Speed;
		}
    
		Position += velocity * (float)delta;
		Position = new Vector2(
		    x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
		    y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}

	private void OnBodyEntered(Node2D body)
	{
	    Hide(); // Player disappears after being hit.
	    EmitSignal(SignalName.Hit);
	    // Must be deferred as we can't change physics properties on a physics callback.
	    GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}

	public void Start(Vector2 position)
	{
	    Position = position;
	    Show();
	    GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
	}
}
