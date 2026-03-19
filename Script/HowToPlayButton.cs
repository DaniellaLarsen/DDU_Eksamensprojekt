using Godot;
using System;

public partial class HowToPlayButton : Node2D
{
	private void ButtonPressedBack()
	{
		GetTree().ChangeSceneToFile("res://Scene/MainMenu.tscn");
	}
}
