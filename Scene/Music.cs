using Godot;
using System;

public partial class Music : AudioStreamPlayer2D
{
	public override void _Ready()
	{
	Finished += () => Play();
	Play();
	}
}
