using Godot;
using System;
using DialogueManagerRuntime; 

public partial class DialogueTrigger : Area2D
{
	[Export] public Resource DialogueResource;
	[Export] public bool IsRepeatable = false; 

	private bool _hasPlayed = false; 

	public void OnBodyEntered(Node2D body)
	{
		
		if (body.Name != "Player" || (_hasPlayed && !IsRepeatable)) return;

		_hasPlayed = true;

		var array = new Godot.Collections.Array<Variant> { Variant.From(this) };
		DialogueManagerRuntime.DialogueManager.ShowDialogueBalloon(DialogueResource, "start", array);
	}

	public void giv_point(int amount)
	{
		SocialBar.Instance.AdjustSocialStatus(amount);
	}
	
	public void RestartGame()
	{
		GetTree().ChangeSceneToFile("res://World.tscn");
	}
	
	
}
