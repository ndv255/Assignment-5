using Godot;
using System;

public partial class LaserDetector : Node2D
{
	[Export] public float LaserLength = 500f;
	[Export] public Color LaserColorNormal = Colors.Green;
	[Export] public Color LaserColorAlert = Colors.Red;
	[Export] public float BoostMultiplier = 1.5f;
	[Export] public float BoostDuration = 1.5f;

	private RayCast2D _rayCast;
	private Line2D _laserBeam;
	private bool _isAlarmActive = false;
	private Timer _alarmTimer;

	public override void _Ready()
	{
		SetupRaycast();
		SetupVisuals();

		_alarmTimer = new Timer();
		_alarmTimer.WaitTime = 1.5f;
		_alarmTimer.OneShot = true;
		AddChild(_alarmTimer);

		
		_alarmTimer.Timeout += ResetAlarm;
	}

	private void SetupRaycast()
	{
		_rayCast = new RayCast2D();
		AddChild(_rayCast);

		_rayCast.TargetPosition = new Vector2(LaserLength, 0);
		_rayCast.CollideWithAreas = true;
		_rayCast.CollideWithBodies = true;
		_rayCast.Enabled = true;
	}

	private void SetupVisuals()
	{
		_laserBeam = new Line2D();
		AddChild(_laserBeam);

		_laserBeam.Width = 3f;
		_laserBeam.DefaultColor = LaserColorNormal;
		_laserBeam.ZIndex = 10;
		_laserBeam.Points = new Vector2[] { Vector2.Zero, new Vector2(LaserLength, 0) };
	}

	public override void _PhysicsProcess(double delta)
	{
		_rayCast.ForceRaycastUpdate();
		UpdateLaserBeam();

		if (_rayCast.IsColliding() && !_isAlarmActive)
		{
			TriggerAlarm();
		}
	}

	private void UpdateLaserBeam()
	{
		Vector2 endPoint = _rayCast.IsColliding()
			? ToLocal(_rayCast.GetCollisionPoint())
			: _rayCast.TargetPosition;

		_laserBeam.Points = new Vector2[] { Vector2.Zero, endPoint };
	}

	private void TriggerAlarm()
	{
		if (_isAlarmActive) return;
		_isAlarmActive = true;

		_laserBeam.DefaultColor = LaserColorAlert;
		_alarmTimer.Start();

		
		var collider = _rayCast.GetCollider();
		if (collider is RigidBody2D rb)
		{
			
			Node? node = rb;
			while (node != null && !(node is PhysicsChain))
				node = node.GetParent();

			if (node is PhysicsChain chain)
			{
				
				chain.BoostSpeed(BoostMultiplier, BoostDuration);
				GD.Print($"LaserDetector: boosted chain '{chain.Name}' by x{BoostMultiplier} for {BoostDuration}s (triggered by {rb.Name})");
			}
			
		}
		

		GD.Print("ALARM! Collision detected!");
	}

	private void ResetAlarm()
	{
		_isAlarmActive = false;
		_laserBeam.DefaultColor = LaserColorNormal;
	}
}
