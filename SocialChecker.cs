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
	// ... resten af koden
		

		// 2. Tjek om spilleren har fået den GODE slutning
		if (status >= 100)
		{
			GetTree().ChangeSceneToFile("res://GoodEnding.tscn");
			return;
		}

		// 3. Tjek om spilleren har fået den DÅRLIGE slutning
		if (status <= 0)
		{
			GetTree().ChangeSceneToFile("res://BadEnding.tscn");
			return;
		}

		// 4. Tjek om der kører en dialog lige nu
		bool isDialogueRunning = Engine.GetSingleton("DialogueManager").Get("is_dialogue_active").AsBool();
		if (isDialogueRunning) return;

		// 5. Vis dialoger baseret på point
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
