using Godot;
using System;

public partial class SocialBar : TextureProgressBar
{
	public static SocialBar Instance { get; private set; }

	[Export] public Color ColorBad = Colors.Red;
	[Export] public Color ColorGood = Colors.Green;

	public override void _Ready()
	{
		Instance = this;
		this.MinValue = 0;
		this.MaxValue = 100;
		
		CallDeferred("SyncWithStats");
	}

	public void AdjustSocialStatus(float amount)
{
	if (PlayerStats.Instance != null)
	{
		PlayerStats.Instance.giv_point(amount);
	}
}

	public void UpdateBarVisual(int currentPercent)
	{
		this.Value = currentPercent;
		UpdateBarAppearance();
	}

	private void UpdateBarAppearance()
	{
		float factor = (float)Value / 100f;
		factor = Mathf.Clamp(factor, 0.0f, 1.0f);
		
		this.TintProgress = ColorBad.Lerp(ColorGood, factor);
	}

	private void SyncWithStats()
	{
		if (PlayerStats.Instance != null)
		{
			UpdateBarVisual(PlayerStats.Instance.SocialPercent);
		}
	}
	
	
}
