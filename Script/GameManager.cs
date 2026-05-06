using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }

	// Vi bruger float her, så det passer med ProgressBar og Lerp
	[Export] public float MoralScore = 0f;

	public override void _EnterTree()
	{
		// Vi bruger _EnterTree i stedet for _Ready, 
		// da det kører før alt andet og sikrer at Instance findes med det samme.
		Instance = this;
	}

	public void AddMoral(float amount)
	{
		MoralScore = Mathf.Clamp(MoralScore + amount, -100f, 100f);
	}
}
