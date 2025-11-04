using Godot;

public partial class LoseZone : Area2D
{
	private bool _triggered = false;

	[Export] public string LoseScenePath = "res://lose_menu.tscn";

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node body)
	{
		if (_triggered) return;
		_triggered = true;

		GetTree().ChangeSceneToFile(LoseScenePath);
	}
}
