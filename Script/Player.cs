using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float speed = 55.0f;
	public string current_dir = "none";
	
	private AudioStreamPlayer2D _woodAudio;
	private AudioStreamPlayer2D _grassAudio;
	private AnimatedSprite2D anim;

	public override void _Ready()
	{
		anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		
		// Vi henter begge referencer med det samme
		_woodAudio = GetNodeOrNull<AudioStreamPlayer2D>("WoodWalking");
		_grassAudio = GetNodeOrNull<AudioStreamPlayer2D>("GrassWalk");

		anim.Play("IdleFront");
	}
		
	public override void _PhysicsProcess(double delta)
{
	PlayerMovement(delta);

	// Find ud af hvilken lyd vi skal bruge lige nu
	AudioStreamPlayer2D activeAudio = GetActiveAudio();

	if (Velocity != Vector2.Zero && activeAudio != null)
	{
		if (!activeAudio.Playing)
		{
			activeAudio.Play();
		}
		
		// Stop den anden lyd, hvis den ved en fejl spiller
		StopInactiveAudio(activeAudio);
	}
	else
	{
		// Vi tilføjer '?' for at sikre, at vi ikke stopper noget, der ikke findes
		_woodAudio?.Stop();
		_grassAudio?.Stop();
	}
}

	private AudioStreamPlayer2D GetActiveAudio()
	{
		string sceneName = GetTree().CurrentScene.Name;
		
		// DEBUG: Dette vil skrive i din konsol, hvad scenen REELT hedder
		// GD.Print("DEBUG: Scenen hedder: " + sceneName);

		if (sceneName == "HouseInside") return _woodAudio;
		if (sceneName == "World") return _grassAudio;
		
		return null;
	}

	private void StopInactiveAudio(AudioStreamPlayer2D active)
	{
		if (active == _woodAudio) _grassAudio?.Stop();
		else _woodAudio?.Stop();
	}

	// Din PlayerMovement og PlayAnimation herunder (behold dem som de er)
	public void PlayerMovement(double delta)
	{
		Vector2 newVelocity = Vector2.Zero;
		if (Input.IsKeyPressed(Key.D)) { current_dir = "right"; PlayAnimation(1); newVelocity.X = speed; }
		else if (Input.IsKeyPressed(Key.A)) { current_dir = "left"; PlayAnimation(1); newVelocity.X = -speed; }
		else if (Input.IsKeyPressed(Key.W)) { current_dir = "up"; PlayAnimation(1); newVelocity.Y = -speed; }
		else if (Input.IsKeyPressed(Key.S)) { current_dir = "down"; PlayAnimation(1); newVelocity.Y = speed; }
		else { PlayAnimation(0); }
		Velocity = newVelocity;
		MoveAndSlide();
	}

	void PlayAnimation(int movement)
	{
		if (current_dir == "right") { anim.FlipH = false; anim.Play(movement == 1 ? "WalkSide" : "IdleSide"); }
		else if (current_dir == "left") { anim.FlipH = true; anim.Play(movement == 1 ? "WalkSide" : "IdleSide"); }
		else if (current_dir == "up") { anim.Play(movement == 1 ? "WalkBack" : "IdleBack"); }
		else if (current_dir == "down") { anim.Play(movement == 1 ? "WalkFront" : "IdleFront"); }
	}
	
	
	
	public void giv_point(int amount)
{
	SocialBar.Instance.AdjustSocialStatus(amount);
}
	
	
	
	
	
	
	// Dine andre variabler (Speed, Animations osv.) herover...

	public override void _Input(InputEvent @event)
	{
		// Vi lytter efter ESC-tasten
		if (@event.IsActionPressed("ui_cancel"))
		{
			TogglePauseMenu();
		}
	}

	private void TogglePauseMenu()
	{
		// Vi henter menuen fra Autoload (root). 
		// Vi bruger GetNodeOrNull for at undgå at spillet crasher hvis den mangler.
		var menu = GetNodeOrNull<CanvasLayer>("/root/EscTabMenu");

		if (menu == null)
		{
			GD.Print("FEJL: Kunne ikke finde EscTabMenu i Autoload. Tjek dine Project Settings!");
			return;
		}

		// Skift pause-status (hvis sand, bliver den falsk - og omvendt)
		bool newPauseState = !GetTree().Paused;
		
		GetTree().Paused = newPauseState;
		menu.Visible = newPauseState;

		// Debug besked i bunden af Godot så du kan se det virker
		GD.Print("Spillet er pauset: " + newPauseState);
	}
	
	
	
	
	
	
	

	
}
