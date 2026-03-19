using Godot;
using System;
using System.Threading.Tasks; 

public partial class Narrator : CanvasLayer
{
	private RichTextLabel _label;
	private Tween _typeTween;
	private Timer _displayTimer;

	public override void _Ready()
	{
		// Find noderne (Sørg for at navnene matcher i din scene)
		_label = GetNode<RichTextLabel>("Panel/RichTextLabel");
		
		// Setup label
		_label.BbcodeEnabled = true;
		_label.Text = "";
		_label.VisibleCharacters = 0;
	}

	// Kald denne metode for at få fortælleren til at tale
	public async void Say(string message, float speed = 0.03f)
	{
		// Stop igangværende animation
		if (_typeTween != null && _typeTween.IsRunning())
			_typeTween.Kill();

		_label.Text = message;
		_label.VisibleCharacters = 0;

		// Skrivemaskine-effekt via Tween
		_typeTween = CreateTween();
		_typeTween.TweenProperty(_label, "visible_characters", message.Length, message.Length * speed);
		
		// Vent på at teksten er skrevet færdig
		await ToSignal(_typeTween, "finished");

		// Lad teksten stå i 3 sekunder og fjern den så (valgfrit)
		await Task.Delay(3000);
		
		// Fade teksten ud hvis ingen ny besked er kommet
		if (_label.Text == message)
		{
			Tween fadeTween = CreateTween();
			fadeTween.TweenProperty(_label, "modulate:a", 0, 0.5f);
			await ToSignal(fadeTween, "finished");
			_label.Text = "";
			_label.Modulate = new Color(1, 1, 1, 1); // Reset alpha til næste gang
		}
	}
}
