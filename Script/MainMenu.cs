using Godot;
using System;

public partial class MainMenu : Control
{
	// Svarer til _ready()
	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}

	private void OnStartPressed()
	{
		GetTree().ChangeSceneToFile("res://Scene/StartScreen.tscn");
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
	
	private void HowToPlayButton()
	{
		GetTree().ChangeSceneToFile("res://Scene/HowToPlayButton.tscn");
	}
	
}
