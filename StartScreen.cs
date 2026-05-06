using Godot;
using System;

public partial class StartScreen : Node2D
{
	
	private void ButtonPressedBack()
	{
		GetTree().ChangeSceneToFile("res://Scene/MainMenu.tscn");
	}
	
	
	private void ButtonPressedContinue()
	{
		GetTree().ChangeSceneToFile("res://Scene/HouseInside.tscn");
	}
	
}
