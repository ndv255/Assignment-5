using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 200f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Vector2.Zero;

		if (Input.IsActionPressed("ui_right")) input.X += 1;
		if (Input.IsActionPressed("ui_left"))  input.X -= 1;
		if (Input.IsActionPressed("ui_down"))  input.Y += 1;
		if (Input.IsActionPressed("ui_up"))    input.Y -= 1;

		if (input.LengthSquared() > 0)
		{
			input = input.Normalized() * Speed;
		}

		Velocity = input;
		MoveAndSlide();
	}
}
