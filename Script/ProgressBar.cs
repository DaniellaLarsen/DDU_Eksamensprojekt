using Godot;
using System;

public partial class ProgressBar : Godot.ProgressBar
{
	[Export] public float LerpSpeed = 5.0f;

	public override void _Ready()
	{
		MinValue = -100;
		MaxValue = 100;
		Value = 0;
		ShowPercentage = false;
	}

	public override void _Process(double delta)
	{
		// Tjek om Instance overhovedet findes
		if (GameManager.Instance != null)
		{
			// Vi tvinger baren til at bevæge sig mod GameManagerens værdi
			float target = GameManager.Instance.MoralScore;
			Value = Mathf.Lerp((float)Value, target, (float)delta * LerpSpeed);
		}

		UpdateBarVisuals();
	}

	private void UpdateBarVisuals()
	{
		StyleBoxFlat fillStyle = GetThemeStylebox("fill") as StyleBoxFlat;
		if (fillStyle != null)
		{
			// Vi bruger 'Value' (den nuværende position af baren) til at styre farven
			if (Value > 15) fillStyle.BgColor = Colors.SpringGreen;
			else if (Value < -15) fillStyle.BgColor = Colors.Crimson;
			else fillStyle.BgColor = Colors.White;
		}
	}
}
