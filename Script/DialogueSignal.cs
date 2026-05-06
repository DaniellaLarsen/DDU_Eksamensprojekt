using Godot;
using System;

public partial class DialogueSignal : Node
{
	[Signal] public delegate void SocialEffectEventHandler(string type);

	public void Trigger(string type)
	{
		EmitSignal(SignalName.SocialEffect, type);
	}
}
