using Godot;
using System;

public partial class GoldLabel : Label
{
	
	public int gold => gold;
	
	public override void _Process(double delta)
	{
		Text = "Gold: " + MyGlobal.Instance.GetGold();
	}
}
