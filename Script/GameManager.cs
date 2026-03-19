using Godot;
using System;

public partial class GameManager : Node
{
	// Statisk variabel så den kan tilgås direkte: GameManager.MoralScore
	public static int MoralScore { get; private set; } = 0;

	public static void UpdateMoral(int amount)
	{
		MoralScore += amount;
		// Sikrer at værdien holder sig mellem -100 og 100
		MoralScore = Mathf.Clamp(MoralScore, -100, 100);
		GD.Print($"Ny moral: {MoralScore}");
	}
}
