using Godot;
using System;

public partial class Quest : Node
{
	[Export] public string QuestName = "Find en Pie";
	public enum Status { Available, Started, ReachedGoal, Finished }
	public Status CurrentStatus = Status.Available;

	public void StartQuest() 
	{
		if (CurrentStatus == Status.Available)
		{
			CurrentStatus = Status.Started;
			GD.Print("Quest startet: " + QuestName);
		}
	}

	public void FinishQuest()
	{
		CurrentStatus = Status.Finished;
		GD.Print("Quest fuldført!");
	}
}
