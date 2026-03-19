using Godot;
using System;

public partial class ProgressBar : Godot.ProgressBar
{
	[Export] public float LerpSpeed = 5.0f;

	public override void _Ready()
	{
		// ProgressBar-indstillinger (kan også sættes i Inspector)
		MinValue = -100;
		MaxValue = 100;
		Value = 0;
		
		// Sørg for at baren ikke viser tal-procenter midt i det hele
		ShowPercentage = false;
	}

	public override void _Process(double delta)
	{
		// 1. Gør bevægelsen glidende (Interpolation)
		Value = Mathf.Lerp((float)Value, GameManager.MoralScore, (float)delta * LerpSpeed);

		// 2. Opdater farven baseret på værdien
		UpdateBarVisuals();
	}

	private void UpdateBarVisuals()
	{
		// Vi henter "fill" stilen fra baren for at ændre farven
		StyleBoxFlat fillStyle = GetThemeStylebox("fill") as StyleBoxFlat;

		if (fillStyle != null)
		{
			if (Value > 15) // Godt (Højre side)
			{
				fillStyle.BgColor = Colors.SpringGreen;
			}
			else if (Value < -15) // Ondt (Venstre side)
			{
				fillStyle.BgColor = Colors.Crimson;
			}
			else // Neutral (Midten)
			{
				fillStyle.BgColor = Colors.White;
			}
		}
	}
}
