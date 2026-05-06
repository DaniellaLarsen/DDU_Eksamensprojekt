using Godot;
using System;

public partial class DialogueEffects : Node
{
	public static DialogueEffects Instance { get; private set; }


	public override void _Ready()
	{
		Instance = this;
	}

public void AddSocial(float amount)
{
	GD.Print("Social change: " + amount);

	if (SocialBar.Instance != null)
	{
		SocialBar.Instance.AdjustSocialStatus(amount);
	}
}


	
	// 1. Definer signalet (Husk 'EventHandler' til sidst i navnet!)
	[Signal]
	public delegate void SocialImpactEventHandler(float amount);

	
	
}
