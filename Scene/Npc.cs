using Godot;
using System;

public partial class Npc : CharacterBody2D
{
	private AnimatedSprite2D _anim;

	public override void _Ready()
	{

		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		

		if (_anim != null)
		{
			_anim.Play("IdleFront");
		}
	}
	
	public void giv_point(float amount)
{

	if (PlayerStats.Instance != null)
	{
		PlayerStats.Instance.giv_point((int)amount);
	}
}
	
	
}
