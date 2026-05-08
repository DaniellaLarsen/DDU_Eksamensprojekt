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

		if (GameManager.Instance != null)
		{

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
			if (Value > 15) fillStyle.BgColor = Colors.SpringGreen;
			else if (Value < -15) fillStyle.BgColor = Colors.Crimson;
			else fillStyle.BgColor = Colors.White;
		}
	}
}
