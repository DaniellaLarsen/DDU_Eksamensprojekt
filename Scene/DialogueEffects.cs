using Godot;
using System;

public partial class DialogueEffects : Node
{
	public static DialogueEffects Instance { get; private set; }


	public override void _Ready()
	{
		Instance = this;
	}

	[Signal]
	public delegate void SocialImpactEventHandler(float amount);

}
