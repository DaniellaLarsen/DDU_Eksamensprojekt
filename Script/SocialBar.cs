using Godot;
using System;

public partial class SocialBar : TextureProgressBar
{
	public static SocialBar Instance { get; private set; }

	[Export] public Color ColorBad = Colors.Red;
	[Export] public Color ColorGood = Colors.Green;
	[Export] public Color ColorNeutral = Colors.White;

	public override void _Ready()
	{
		Instance = this;

		// --- NY KODE: FORBINDELSE TIL SIGNAL BUS ---
		// Vi finder den globale 'DialogueSignalBus' i projektets rod
		var signalBus = GetNodeOrNull<DialogueSignal>("/root/DialogueSignal");
		
		if (signalBus != null)
		{
			// Vi lytter efter signalet 'SocialEffect' og kører 'OnSocialEffectTriggered'
			signalBus.SocialEffect += OnSocialEffectTriggered;
		}
		// -------------------------------------------

		Value = 5;
		UpdateBarAppearance();
	}

	// Denne metode modtager "flaget" fra din dialog (f.eks. "good" eller "bad")
	private void OnSocialEffectTriggered(string type)
	{
		if (type == "good")
		{
			AdjustSocialStatus(10); // Her styrer du værdien for alle "gode" valg
		}
		else if (type == "bad")
		{
			AdjustSocialStatus(-10); // Her styrer du værdien for alle "dårlige" valg
		}
		else if (type == "neutral")
		{
			AdjustSocialStatus(2);
		}
	}

	public void AdjustSocialStatus(float amount)
	{
		Value += amount;
		Value = Mathf.Clamp(Value, MinValue, MaxValue);

		UpdateBarAppearance();
	}

	private void UpdateBarAppearance()
	{
		float lerpFactor = (float)(Value / MaxValue);
		Color nextColor = ColorBad.Lerp(ColorGood, lerpFactor);
		TintProgress = nextColor;
	}

	public void OnSocialImpactReceived(float amount) 
	{
		AdjustSocialStatus(amount);
	}
	
	
	
	
	
	
}
