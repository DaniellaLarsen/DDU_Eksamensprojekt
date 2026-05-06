using Godot;
using System;

public partial class PlayerStats : Node
{
	// I C# definerer vi signals ved hjælp af delegates
	[Signal]
	public delegate void SocialScoreChangedEventHandler(int newValue);

	private int _socialScore = 0;

	// Vi bruger en C# Property med en get og set
	public int SocialScore
	{
		get { return _socialScore; }
		set
		{
			// Vi sikrer, at værdien altid er mellem -100 og 100
			_socialScore = Mathf.Clamp(value, -100, 100);
			
			// Udsend signalet, når værdien ændres
			EmitSignal(SignalName.SocialScoreChanged, _socialScore);
		}
	}
}
