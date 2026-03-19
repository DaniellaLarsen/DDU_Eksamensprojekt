using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float speed = 55.0f;
	public string current_dir = "none";

	AnimatedSprite2D anim;

	public override void _Ready()
	{
		anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		anim.Play("IdleFront");
		GD.Print("Debug: Player is ready.");
		
	}
		
	public override void _PhysicsProcess(double delta)
	{
		PlayerMovement(delta);
	}

	public void PlayerMovement(double delta)
	{
		if (Input.IsKeyPressed(Key.D))
		{
			current_dir = "right";
			PlayAnimation(1);
			Velocity = new Vector2(speed, 0);
		}
		else if (Input.IsKeyPressed(Key.A))
		{
			current_dir = "left";
			PlayAnimation(1);
			Velocity = new Vector2(-speed, 0);
		}
		else if (Input.IsKeyPressed(Key.W))
		{
			current_dir = "up";
			PlayAnimation(1);
			Velocity = new Vector2(0, -speed);
		}
		else if (Input.IsKeyPressed(Key.S))
		{
			current_dir = "down";
			PlayAnimation(1);
			Velocity = new Vector2(0, speed);
		}
		else if (Input.IsKeyPressed(Key.E))
		{
			
		}
		else
		{
			PlayAnimation(0);
			Velocity = Vector2.Zero;
		}

		MoveAndSlide();
	}

	// Bestemmer hvilken animation der skal afspilles
	void PlayAnimation(int movement)
	{
		string dir = current_dir;

		if (dir == "right")
		{
			anim.FlipH = false;

			if (movement == 1)
				anim.Play("WalkSide");
			else
				anim.Play("IdleSide");
		}
		else if (dir == "left")
		{
			anim.FlipH = true;

			if (movement == 1)
				anim.Play("WalkSide");
			else
				anim.Play("IdleSide");
		}
		else if (dir == "up")
		{
			if (movement == 1)
				anim.Play("WalkBack");
			else
				anim.Play("IdleBack");
		}
		else if (dir == "down")
		{
			if (movement == 1)
				anim.Play("WalkFront");
			else
				anim.Play("IdleFront");
		}
	}
	
	
	
	
	
	
	
	
}
