using Godot;
using System;

public partial class Esctab : CanvasLayer
{
	
	public void BackToGame()
	{

		GetTree().Paused = false;
		

		this.Visible = false;
	}


public override void _Ready()
{

	this.Visible = false;
}


	

public void ExitGame()
{
	GetTree().Quit();
}


}
