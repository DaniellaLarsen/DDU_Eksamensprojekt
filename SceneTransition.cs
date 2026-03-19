using Godot;
using System;

public partial class SceneTransition : CanvasLayer
{
	private AnimationPlayer _animPlayer;
	private ColorRect _rect;

	public override void _Ready()
	{
		_animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_rect = GetNode<ColorRect>("ColorRect");

		// Sørg for at den starter som usynlig, så vi kan se spillet
		_rect.Modulate = new Color(0, 0, 0, 0);
		_rect.Visible = true;
	}

	public async void ChangeScene(string targetPath)
	{
		// Spiller animationen fra 0 til 0.5 (mod sort)
		_animPlayer.Play("fade");
		await ToSignal(_animPlayer, "animation_finished");

		// Skift selve scenen mens alt er sort
		GetTree().ChangeSceneToFile(targetPath);

		// Spiller samme animation baglæns (fra sort til gennemsigtig)
		_animPlayer.PlayBackwards("fade");
	}
}
