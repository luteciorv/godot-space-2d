using Godot;
using System.Threading.Tasks;

namespace firstgame.scripts;

public partial class Main : Node
{
	[Export]
	public PackedScene MobScene { get; set; }

	private int _score;
	private Player _player;
	private Mob _mob;
	private Hud _hud;

	private Marker2D _startPosition;

	private AudioStreamPlayer2D _music;
	private AudioStreamPlayer2D _deathSound;

	private Timer _mobTimer;
	private Timer _scoreTimer;    
	private Timer _startTimer;    

    public override void _Ready()
    {
		_player = GetNode<Player>("Player");
        _hud = GetNode<Hud>("HUD");

        _startPosition = GetNode<Marker2D>("StartPosition");

        _music = GetNode<AudioStreamPlayer2D>("Music");
        _deathSound = GetNode<AudioStreamPlayer2D>("DeathSound");

        _mobTimer = GetNode<Timer>("MobTimer");
        _scoreTimer = GetNode<Timer>("ScoreTimer");
        _startTimer = GetNode<Timer>("StartTimer");

        GetTree().CallGroup("mobs", Node.MethodName.QueueFree);
    }

	public void GameOver()
	{
		_mobTimer.Stop();
		_scoreTimer.Stop();
		_ = GameOverAsync();

        _music.Stop();
        _deathSound.Play();
    }

	public async Task GameOverAsync() =>
		await _hud.ShowGameOver();

	public void NewGame()
	{
		_score = 0;
		
		_player.Start(_startPosition.Position);

		_startTimer.Start();

		_hud.UpdateScore(_score);
		_hud.ShowMessage("Get Ready!");

		_music.Play();
	}

	private void OnUpdateScore()
	{
		_score++;
		_hud.UpdateScore(_score);
	}

    private void OnResetTimers()
	{
		_mobTimer.Start();
		_scoreTimer.Start();
	}

    private void OnSpawnMob()
	{
		Mob mob = MobScene.Instantiate<Mob>();

		var mobSpawnLocation = GetNode<PathFollow2D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();

		mob.Position = mobSpawnLocation.Position;

		float direction = mobSpawnLocation.Rotation + (Mathf.Pi / 2);
		direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		mob.Rotation = direction;

		var velocity = new Vector2(GD.RandRange(150, 250), 0);
		mob.LinearVelocity = velocity.Rotated(direction);

		AddChild(mob);
	}
}
