using Godot;
using System;

public partial class MyGlobal : Node
{
	public static MyGlobal Instance;

	private int gold = 10;


	public System.Collections.Generic.HashSet<string> CompletedDialogues = new();


	[Signal]
	public delegate void GoldChangedEventHandler(int newValue);

	public override void _Ready()
	{
		Instance = this;
	}

	public int GetGold()
	{
		return gold;
	}

	public void AddGold(int amount)
	{
		gold += amount;
		EmitSignal(SignalName.GoldChanged, gold);
	}

	public bool SpendGold(int amount)
	{
		if (gold >= amount)
		{
			gold -= amount;
			EmitSignal(SignalName.GoldChanged, gold);
			return true;
		}
		return false;
	}
	
	
}
