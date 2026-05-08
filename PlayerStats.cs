using Godot;
using System;
using DialogueManagerRuntime;

public partial class PlayerStats : Node
{
	public static PlayerStats Instance { get; private set; }

	[Export] public int SocialPercent = 50; 

	[Export] public bool HasPie = false;
	[Export] public bool EdmundQuestActive = false;
	[Export] public bool EdmundQuestFinished = false;
	[Export] public int Gold = 5;
	
	[Export] public bool JamesQuestActive = false;
	[Export] public bool HasAnimalFeed = false;
	[Export] public bool IsFeedPoisoned = false;
	[Export] public bool JamesQuestFinished = false;

	public string CurrentQuestTitle = "";
	public string CurrentQuestDescription = "";

	[Export] public AudioStreamPlayer2D DialogueSound;

	public override void _Ready()
	{
		Instance = this;
		
		var dm = GetNode("/root/DialogueManager");
		if (dm != null)
		{
			dm.Connect("dialogue_started", Callable.From((RefCounted res) => OnDialogueStarted(res)));
		}
	}

	public void giv_point(float amount)
	{
		SocialPercent += (int)amount;
		SocialPercent = Mathf.Clamp(SocialPercent, 0, 100);
		
		GD.Print("Ny score: " + SocialPercent);

		if (SocialBar.Instance != null)
		{
			SocialBar.Instance.UpdateBarVisual(SocialPercent);
		}
	}

	public void StartEdmundQuest()
	{
		EdmundQuestActive = true;
		CurrentQuestTitle = "Sultne Edmund";
		CurrentQuestDescription = "- Find en taerte hos Cindy";
		UpdatePlayerUI();
	}
	
	
	public void StartJamesQuest()
{
	JamesQuestActive = true;
	CurrentQuestTitle = "Farmer's Helper";
	CurrentQuestDescription = "- Buy animal feed from Cindy";
	UpdatePlayerUI();
}
	
	
	

	public void UpdatePlayerUI()
	{
		if (Player.Instance != null) Player.Instance.UpdateUI();
	}
	
	
	
	private void OnDialogueStarted(RefCounted resource)
{
	if (Player.Instance != null && Player.Instance.DialogueSound != null)
	{
		Player.Instance.DialogueSound.Play();
		GD.Print("Lyd afspilles nu!");
	}
}
	
	
	
	public void TriggerBadEnding()
{
	if (SceneManager.Instance != null)
	{
		SceneManager.Instance.ChangeScene("res://Scenes/BadEnding.tscn");
	}
}

public void TriggerGoodEnding()
{
	if (SceneManager.Instance != null)
	{
		SceneManager.Instance.ChangeScene("res://Scenes/GoodEnding.tscn");
	}
}
	
	
	
	
	
}
	
	
