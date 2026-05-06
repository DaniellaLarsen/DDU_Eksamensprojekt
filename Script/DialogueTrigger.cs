using Godot;
using System;
using DialogueManagerRuntime; 

public partial class DialogueTrigger : Area2D
{
	[Export] public Resource DialogueResource;
	[Export] public bool IsRepeatable = false; // Sæt til false som standard

	private bool _hasPlayed = false; // Holder styr på om den har kørt

	public void OnBodyEntered(Node2D body)
	{
		// Hvis det ikke er spilleren, ELLER hvis den allerede har kørt (og ikke skal gentages), så stop her.
		if (body.Name != "Player" || (_hasPlayed && !IsRepeatable)) return;

		_hasPlayed = true; // Marker at nu kører vi!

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
