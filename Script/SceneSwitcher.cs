using Godot;
using System;

public partial class SceneSwitcher : Area2D
{
	// Denne er til at vælge selve scenen (.tscn filen)
[Export(PropertyHint.File, "*.tscn")]
public string TargetScenePath { get; set; }

[Export] public Vector2 TargetSpawnPoint;

	private bool _isPlayerInside = false;

	public override void _Ready()
	{
		// Vi forbinder signalerne via kode for at være sikre på, de virker
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
{
	// Vi bruger Key.E direkte her, så det matcher din Player-kode
	if (_isPlayerInside && Input.IsActionJustPressed("EnterHouse"))
	{
		if (!string.IsNullOrEmpty(TargetScenePath))
		{
			GetTree().ChangeSceneToFile(TargetScenePath);
		}
		else
		{
			GD.Print("FEJL: Du har glemt at vælge en scene i Inspector!");
		}
	}
}

	private void OnBodyEntered(Node2D body)
{
	// Tjekker om den krop der træder ind er i gruppen "Player"
	if (body.IsInGroup("Player")) 
	{
		_isPlayerInside = true;
	}
}

private void OnBodyExited(Node2D body)
{
	if (body.IsInGroup("Player"))
	{
		_isPlayerInside = false;
	}
}

	private void ChangeToScene(string scenePath)
	{
		GetTree().ChangeSceneToFile(scenePath);
		Player player = (Player)GetTree().GetFirstNodeInGroup("Player");
		player.GlobalPosition = TargetSpawnPoint;
	}










}
