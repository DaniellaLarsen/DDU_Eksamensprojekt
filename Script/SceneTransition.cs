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

		_rect.Modulate = new Color(0, 0, 0, 0);
		_rect.Visible = true;
	} 

	public async void ChangeScene(string targetPath)
	{
		_animPlayer.Play("fade");
		await ToSignal(_animPlayer, "animation_finished");

		GetTree().ChangeSceneToFile(targetPath);

		_animPlayer.PlayBackwards("fade");
	}
}
