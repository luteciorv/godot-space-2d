using Godot;
using System.Threading.Tasks;

namespace firstgame.scripts;

public partial class Hud : CanvasLayer
{
	[Signal]
	public delegate void StartGameEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ShowMessage(string text)
	{
		var message = GetNode<Label>("Message");
		message.Text = text;
		message.Show();

		GetNode<Timer>("MessageTimer").Start();
	}

	public async Task ShowGameOver()
	{
		ShowMessage("Game Over");

		var messageTimer = GetNode<Timer>("MessageTimer");
		await ToSignal(messageTimer, Timer.SignalName.Timeout);

		var message = GetNode<Label>("Message");
		message.Text = "Dodge to Survive!";
		message.Show();

		await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
		GetNode<Button>("Start").Show();
	}

	public void UpdateScore(int score)
	{
		GetNode<Label>("Score").Text = score.ToString();
	}

	private void OnStartButtonPressed()
	{
		GetNode<Button>("Start").Hide();
		EmitSignal(SignalName.StartGame);
	}

	private void OnMessageTimerTimeout()
	{
		GetNode<Label>("Message").Hide();
	}

}
