using Godot;
using System;

public partial class Npc : CharacterBody2D
{
	private AnimatedSprite2D _anim;

	public override void _Ready()
	{
		// Vi henter referencen til din AnimatedSprite2D
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		
		// Start animationen med det samme
		if (_anim != null)
		{
			_anim.Play("IdleFront");
		}
	}
}
