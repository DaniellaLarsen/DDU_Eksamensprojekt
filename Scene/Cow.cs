using Godot;
using System;

public partial class Cow : CharacterBody2D
{
	enum State { Idle, Eat, Wander }
	private State _currentState = State.Idle;

	[Export] public float Speed = 15.0f;
	// Rect2(x, y, bredde, højde) - her definerer du hvor langt fra deres startpunkt de må gå
	[Export] public Rect2 FenceArea = new Rect2(-8, -8, 8, 8); 

	private Vector2 _targetPosition;
	private Vector2 _homePosition; // Holder styr på indhegningens midte
	private AnimatedSprite2D _sprite;
	private Timer _timer;
	private RandomNumberGenerator _rng = new RandomNumberGenerator();

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_timer = GetNode<Timer>("Timer");
		_timer.Timeout += OnTimerTimeout;
		
		_homePosition = GlobalPosition; // Gemmer hvor koen starter i banen
		_rng.Randomize();
		PickNewState();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_currentState == State.Wander)
		{
			MoveToTarget();
		}
		else
		{
			Velocity = Vector2.Zero;
			_sprite.Play(_currentState == State.Eat ? "Eat" : "IdleSide");
		}

		MoveAndSlide();
	}

	private void MoveToTarget()
	{
		Vector2 direction = Position.DirectionTo(_targetPosition);
		Velocity = direction * Speed;

		UpdateWalkAnimation(direction);

		if (Position.DistanceTo(_targetPosition) < 4.0f)
		{
			PickNewState();
		}
	}

	private void UpdateWalkAnimation(Vector2 dir)
	{
		if (Mathf.Abs(dir.X) > Mathf.Abs(dir.Y))
		{
			_sprite.Play("WalkSide");
			_sprite.FlipH = dir.X < 0;
		}
		else
		{
			_sprite.Play(dir.Y > 0 ? "WalkFront" : "WalkBack");
		}
	}

	private void PickNewState()
	{
		_currentState = (State)_rng.RandiRange(0, 2);

		if (_currentState == State.Wander)
		{
			// Vælg et tilfældigt punkt baseret på startpositionen + FenceArea
			float randomX = _rng.RandfRange(FenceArea.Position.X, FenceArea.End.X);
			float randomY = _rng.RandfRange(FenceArea.Position.Y, FenceArea.End.Y);
			_targetPosition = _homePosition + new Vector2(randomX, randomY);
		}

		_timer.Start(_rng.RandfRange(3.0f, 7.0f));
	}

	private void OnTimerTimeout()
	{
		PickNewState();
	}
}
