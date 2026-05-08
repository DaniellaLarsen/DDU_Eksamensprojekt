using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }


	[Export] public float MoralScore = 0f;

	public override void _EnterTree()
	{
		
		Instance = this;
	}

	public void AddMoral(float amount)
	{
		MoralScore = Mathf.Clamp(MoralScore + amount, -100f, 100f);
	}
	
	
	
	
	
	
	
	
	
	
	
	
}
