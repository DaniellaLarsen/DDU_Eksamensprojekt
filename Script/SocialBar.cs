using Godot;
using System;

public partial class SocialBar : TextureProgressBar
{
	// Vi definerer farverne som felter
	[Export] public Color ColorBad = Colors.Red;
	[Export] public Color ColorGood = Colors.Green;
	[Export] public Color ColorNeutral = Colors.White;

	public override void _Ready()
	{
		// Sæt startværdien til midten (neutral)
		Value = 50;
		UpdateBarAppearance();
	}

	// Kald denne metode når spilleren tager et valg
	public void AdjustSocialStatus(float amount)
	{
		Value += amount;
		// Sørg for at værdien holder sig inden for 0 og 100
		Value = Mathf.Clamp(Value, MinValue, MaxValue);
		
		UpdateBarAppearance();
	}

	private void UpdateBarAppearance()
	{
		// Beregn en værdi mellem 0.0 og 1.0 til farve-blanding
		float lerpFactor = (float)(Value / MaxValue);

		// Lerp blander farverne (0.0 = rød, 1.0 = grøn)
		Color nextColor = ColorBad.Lerp(ColorGood, lerpFactor);

		// TintProgress er det felt, der farver din hvide tekstur
		TintProgress = nextColor;
	}
}
