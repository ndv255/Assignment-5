using Godot;
using System.Collections.Generic;

public partial class PhysicsChain : Node2D
{
	[Export] public int ChainSegments = 5;
	[Export] public float SegmentDistance = 4f;
	[Export] public PackedScene SegmentScene;

	
	[Export] public int SegmentCollisionLayer = 1;
	[Export] public int SegmentCollisionMask = 1;

	
	[Export] public float PlayerForce = 500f;

	
	public List<RigidBody2D> Segments => _segments;

	private List<RigidBody2D> _segments = new();
	private List<Joint2D> _joints = new();

	public override void _Ready()
	{

		CreateChain();
	}

	private void CreateChain()
	{

		var anchor = new StaticBody2D();
		anchor.Name = "ChainAnchor";
		AddChild(anchor);
		anchor.Position = Vector2.Zero;

		RigidBody2D previous = null;

		
		uint layerMask = (SegmentCollisionLayer >= 1) ? (uint)(1 << (SegmentCollisionLayer - 1)) : 0u;
		uint collideMask = (SegmentCollisionMask >= 1) ? (uint)(1 << (SegmentCollisionMask - 1)) : 0u;

		for (int i = 0; i < ChainSegments; i++)
		{
			var inst = (RigidBody2D)SegmentScene.Instantiate();
			inst.Name = $"Segment_{i}";
			AddChild(inst);

			
			inst.Position = new Vector2(0, SegmentDistance * (i + 1));

			
			inst.GravityScale = 0f;

		
			if (layerMask != 0u) inst.CollisionLayer = layerMask;
			if (collideMask != 0u) inst.CollisionMask = collideMask;

			inst.Sleeping = false;

			_segments.Add(inst);

		
			PinJoint2D joint = new PinJoint2D();
			if (previous == null)
			{
				joint.NodeA = GetPathTo(anchor);
				joint.NodeB = GetPathTo(inst);
				joint.Position = (anchor.Position + inst.Position) * 0.5f;
			}
			else
			{
				joint.NodeA = GetPathTo(previous);
				joint.NodeB = GetPathTo(inst);
				joint.Position = (previous.Position + inst.Position) * 0.5f;
			}

			AddChild(joint);
			_joints.Add(joint);

			previous = inst;
		}

		GD.Print($"Created chain with {_segments.Count} segments and {_joints.Count} joints.");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_segments.Count == 0)
			return;

		Vector2 input = Vector2.Zero;
		if (Input.IsActionPressed("ui_right")) input.X += 1;
		if (Input.IsActionPressed("ui_left")) input.X -= 1;
		if (Input.IsActionPressed("ui_down")) input.Y += 1;
		if (Input.IsActionPressed("ui_up")) input.Y -= 1;

		if (input != Vector2.Zero)
		{
			input = input.Normalized() * PlayerForce;

			
			foreach (var seg in _segments)
			{
				seg.Sleeping = false;
				seg.ApplyCentralImpulse(input * (float)delta);
				seg.AngularVelocity = 0;
				seg.AngularDamp = 30;
			}
		}
	}
	public async void BoostSpeed(float boostAmount, float duration)
	{
		float originalForce = PlayerForce;
		PlayerForce *= boostAmount;
		GD.Print($"Speed boosted to {PlayerForce}");

		await ToSignal(GetTree().CreateTimer(duration), SceneTreeTimer.SignalName.Timeout);

		PlayerForce = originalForce;
		GD.Print("Speed boost ended");
	}
	
	private void DebugSegmentCollisions()
	{
		foreach (var seg in _segments)
		{
			GD.Print($"Segment '{seg.Name}' layer={seg.CollisionLayer} mask={seg.CollisionMask} sleeping={seg.Sleeping}");
			CollisionShape2D cs = seg.GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
			if (cs == null)
			{
				foreach (var child in seg.GetChildren())
				{
					if (child is CollisionShape2D childCs)
					{
						cs = childCs;
						break;
					}
				}
			}

		}
	}
}
