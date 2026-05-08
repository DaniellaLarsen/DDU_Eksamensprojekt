using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public static Player Instance { get; private set; }

	public const float speed = 55.0f;
	public string current_dir = "none";
	
	private AudioStreamPlayer2D _woodAudio;
	private AudioStreamPlayer2D _grassAudio;
	[Export] public AudioStreamPlayer2D DialogueSound;
	private AnimatedSprite2D anim;


	private VBoxContainer _questTracker;
	private Label _questTitle;
	private Label _questDescription;
	private Label _goldLabel;
	private TextureRect _pieIcon;

	public override void _Ready()
	{
		
	_woodAudio = GetNodeOrNull<AudioStreamPlayer2D>("WoodWalking");
	_grassAudio = GetNodeOrNull<AudioStreamPlayer2D>("GrassWalk");
		
		Instance = this;
	anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

	
	_questTracker = GetNodeOrNull<VBoxContainer>("Camera2D/CanvasLayer/SocialBar/HUD/QuestTracker");
	_questTitle = GetNodeOrNull<Label>("Camera2D/CanvasLayer/SocialBar/HUD/QuestTracker/QuestTitle");
	_questDescription = GetNodeOrNull<Label>("Camera2D/CanvasLayer/SocialBar/HUD/QuestTracker/QuestDescription");
	_goldLabel = GetNodeOrNull<Label>("Camera2D/CanvasLayer/SocialBar/HUD/GoldLabel");
	_pieIcon = GetNodeOrNull<TextureRect>("Camera2D/CanvasLayer/SocialBar/HUD/HotBar/PieIcon");

	if (_questTracker == null) 
	{
		GD.Print("FEJL: Koden kunne ikke finde QuestTracker! Tjek om navnet er stavet rigtigt i Godot.");
	}

	UpdateUI();
	}


	public void UpdateUI()
	{

	if (_questTracker == null || _questTitle == null) return;


	if (_goldLabel != null) _goldLabel.Text = "Guld: " + PlayerStats.Instance.Gold;
	

	if (_pieIcon != null) _pieIcon.Visible = PlayerStats.Instance.HasPie;


	if (PlayerStats.Instance.EdmundQuestActive && !PlayerStats.Instance.EdmundQuestFinished)
	{
		_questTracker.Visible = true;
		_questTitle.Text = PlayerStats.Instance.CurrentQuestTitle;
		_questDescription.Text = PlayerStats.Instance.CurrentQuestDescription;
	}
	else
	{
		_questTracker.Visible = false;
	}
	}

	public override void _PhysicsProcess(double delta)
	{
		PlayerMovement(delta);
		HandleWalkingAudio();
	}

	private void HandleWalkingAudio()
	{
		AudioStreamPlayer2D activeAudio = GetActiveAudio();

		if (Velocity != Vector2.Zero && activeAudio != null)
		{
			if (!activeAudio.Playing) activeAudio.Play();
			StopInactiveAudio(activeAudio);
		}
		else
		{
			_woodAudio?.Stop();
			_grassAudio?.Stop();
		}
	}

	private AudioStreamPlayer2D GetActiveAudio()
	{
		string sceneName = GetTree().CurrentScene.Name;
		if (sceneName == "HouseInside") return _woodAudio;
		if (sceneName == "World") return _grassAudio;
		return null;
	}

	private void StopInactiveAudio(AudioStreamPlayer2D active)
	{
		if (active == _woodAudio) _grassAudio?.Stop();
		else _woodAudio?.Stop();
	}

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

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel")) TogglePauseMenu();
	}

	private void TogglePauseMenu()
	{
		var menu = GetNodeOrNull<CanvasLayer>("/root/EscTabMenu");
		if (menu == null) return;

		bool newPauseState = !GetTree().Paused;
		GetTree().Paused = newPauseState;
		menu.Visible = newPauseState;
	}
	
	
	
	
	

	
}
