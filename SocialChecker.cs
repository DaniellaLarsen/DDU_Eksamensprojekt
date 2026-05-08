using Godot;
using System;

public partial class SocialChecker : Node
{
	[Export] public Resource DialogueResource;
	
	private bool _godVist = false;
	private bool _daarligVist = false;

	public override void _Process(double delta)
	{
		
		GD.Print("Jeg tjekker status lige nu: " + SocialBar.Instance.Value);
	
	float status = (float)SocialBar.Instance.Value;

		if (status >= 100)
		{
			GetTree().ChangeSceneToFile("res://GoodEnding.tscn");
			return;
		}

		if (status <= 0)
		{
			GetTree().ChangeSceneToFile("res://BadEnding.tscn");
			return;
		}

		bool isDialogueRunning = Engine.GetSingleton("DialogueManager").Get("is_dialogue_active").AsBool();
		if (isDialogueRunning) return;

		if (status >= 75 && !_godVist)
		{
			_godVist = true;
			_daarligVist = false;
			var array = new Godot.Collections.Array<Variant> { Variant.From(this) };
			DialogueManagerRuntime.DialogueManager.ShowDialogueBalloon(DialogueResource, "god", array);
		}
		else if (status <= 25 && !_daarligVist)
		{
			_daarligVist = true;
			_godVist = false;
			var array = new Godot.Collections.Array<Variant> { Variant.From(this) };
			DialogueManagerRuntime.DialogueManager.ShowDialogueBalloon(DialogueResource, "daarlig", array);
		}
	}
}
