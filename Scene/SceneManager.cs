using Godot;
using System;

public partial class SceneManager : CanvasLayer
{
	public static SceneManager Instance { get; private set; }
	[Export] private AnimationPlayer _animPlayer;

	public override void _Ready()
	{
		Instance = this;

	}

	public async void ChangeScene(string scenePath)
	{

		_animPlayer.Play("FadeToBlack");
		await ToSignal(_animPlayer, "animation_finished");


		GetTree().ChangeSceneToFile(scenePath);


		_animPlayer.Play("FadeFromBlack");
	}
	
	public void TriggerBadEnding()
{
	if (SceneManager.Instance != null)
	{

		SceneManager.Instance.ChangeScene("res://Scene/BadEnding.tscn");
	}
	else
	{

		GetTree().ChangeSceneToFile("res://Scene/BadEnding.tscn");
	}
}
	
	
	
}
