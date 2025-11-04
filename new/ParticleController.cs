using Godot;

public partial class ParticleController : GpuParticles2D
{
	private ShaderMaterial _shaderMaterial;
	private double _timeAcc = 0.0;

	public override void _Ready()
	{
		Shader shader = GD.Load<Shader>("res://custom_particle.gdshader");
		_shaderMaterial = new ShaderMaterial
		{
			Shader = shader
		};

		Material = _shaderMaterial;

		Texture = GD.Load<Texture2D>("res://particle.png");

		Amount = 300;
		Lifetime = 1.6f;
		OneShot = false;
		Emitting = true;
		SpeedScale = 1.0f;

		var proc = new ParticleProcessMaterial();

		proc.InitialVelocityMin = 120.0f;
		proc.InitialVelocityMax = 180.0f;

		proc.Direction = new Vector3(0, -1, 0); 

		proc.Spread = 35.0f;

		
		proc.Gravity = new Vector3(0, 60, 0);

	
		proc.ScaleMin = 0.4f;
		proc.ScaleMax = 0.8f;

		proc.LifetimeRandomness = 0.4f;

		proc.AngularVelocityMin = -90.0f;
		proc.AngularVelocityMax = 90.0f;

		ProcessMaterial = proc;

		_shaderMaterial.SetShaderParameter("wave_intensity", 0.12f);
		_shaderMaterial.SetShaderParameter("wave_freq", 10.0f);
		_shaderMaterial.SetShaderParameter("wave_speed", 3.0f);
		_shaderMaterial.SetShaderParameter("color_start", new Color(1.0f, 0.5f, 0.0f, 1.0f));
		_shaderMaterial.SetShaderParameter("color_end",   new Color(1.0f, 0.0f, 0.5f, 1.0f));
	}

	public override void _Process(double delta)
	{
		_timeAcc += delta;

		float pulse = 0.08f + Mathf.Abs(Mathf.Sin((float)_timeAcc * 1.8f)) * 0.12f;
		_shaderMaterial.SetShaderParameter("wave_intensity", pulse);

	
	}
}
