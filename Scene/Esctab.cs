using Godot;
using System;

public partial class Esctab : CanvasLayer
{
	// Denne funktion skal forbindes til din knaps "pressed" signal i Godot
	public void BackToGame()
	{
		// Start spillet igen
		GetTree().Paused = false;
		
		// Skjul menuen
		this.Visible = false;
	}


public override void _Ready()
{
	// Skjuler menuen så snart spillet starter
	this.Visible = false;
}


	

public void ExitGame()
{
	GetTree().Quit();
}


}
