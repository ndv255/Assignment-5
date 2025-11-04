using Godot;

public partial class WinZone : Area2D
{
	private bool _triggered = false;

	[Export] public string WinScenePath = "res://Win_menu.tscn";

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node body)
	{
		if (_triggered) return;
		_triggered = true;

		GetTree().ChangeSceneToFile(WinScenePath);
	}
}
