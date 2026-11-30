using Godot;

public partial class Player : CharacterBody3D
{
	// ===== Variables =====
	[Export] protected float MaxHealth = 100f;

	public float CurrentHealth { get; private set; }

	public int Points { get; set; }

	[Export] protected float WalkSpeed = 6f;

	[Export] protected float Acceleration = 10f;

	[Export] protected float Friction = 12f;

	[Export] protected float JumpVelocity = 3f;

	[Export] protected float MouseSensitivity = 0.15f;
	
	public MagicController MagicController { get; private set; }

	public SpellSpawn SpellSpawn { get; private set; }
	
	private HordeSystem HordeSystem;

	private CanvasLayer GameOver;

	private CanvasLayer ShopInteract;
		
	public bool EnTienda = false;

	// ===== Camara =====

	private Camera3D _camera;

	// Rotación vertical acumulada
	private float _pitch = 0f;

	public override void _Ready()
	{
		Points = 0;
		CurrentHealth = MaxHealth;
	
		AddToGroup("player");

		HordeSystem = GetNode<HordeSystem>("/root/HordeSystem") as HordeSystem;

		MagicController = GetNode<MagicController>("MagicController");

		GameOver = GetNode<CanvasLayer>("GameOver");

		ShopInteract = GetNode<CanvasLayer>("ShopInteract");

		SpellSpawn = GetNode<SpellSpawn>("SpellSpawn");
		// Magia inicial
		MagicController.EquipMagic(
			new FireballMagic()
		);
	
		_camera = GetNode<Camera3D>("Camera3D");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("cast_spell"))
		{
			MagicController.Cast(this);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			// Rotación horizontal del jugador
				RotateY(Mathf.DegToRad(-motion.Relative.X * MouseSensitivity));

			// Rotación vertical de la cámara
				_pitch -= motion.Relative.Y * MouseSensitivity;
				_pitch = Mathf.Clamp(_pitch, -89f, 89f);

				_camera.RotationDegrees = new Vector3(_pitch, 0, 0);
		}
	}


	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		// Aplicar gravedad
		if (!IsOnFloor())
		{
			Velocity += Vector3.Down * ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle() * dt;
		}

		// Salto
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			Velocity = new Vector3(
				Velocity.X,
				JumpVelocity,
				Velocity.Z
			);
		}

		// Obtener dirección de entrada
		Vector2 input = Input.GetVector(
			"move_left",
			"move_right",
			"move_forward",
            "move_back"
		);

		// Dirección respecto a donde mira el jugador
		Vector3 direction =
			(Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();

		Vector3 horizontalVelocity = new Vector3(
			Velocity.X,
			0,
			Velocity.Z
		);

		if (direction != Vector3.Zero)
		{
			horizontalVelocity = horizontalVelocity.Lerp(
				direction * WalkSpeed,
				Acceleration * dt
			);
		}
		else
		{
			horizontalVelocity = horizontalVelocity.Lerp(
				Vector3.Zero,
				Friction * dt
			);
		}

		Velocity = new Vector3(
			horizontalVelocity.X,
			Velocity.Y,
			horizontalVelocity.Z
		);
		

		if (EnTienda == true)
		{
			ShopInteract.Visible = true;
			if (Input.IsActionPressed("interact") && CurrentHealth < 100 && Points >= 1500)
			{
				Points -= 1500;
				CurrentHealth = MaxHealth;
			}
		}
		if (EnTienda == false)
		{
			ShopInteract.Visible = false;	
		}


		MoveAndSlide();
	}
	public void TakeDamage(float damage)
{
	CurrentHealth -= damage;

	GD.Print($"El jugador recibió {damage} de daño. Vida: {CurrentHealth}");

	if (CurrentHealth <= 0)
	{
		CurrentHealth = 0;
		Die();
	}
}
	public void Curarse(int vida)
	{
		CurrentHealth = vida;
	}

	private void Die()
	{
		GD.Print("El jugador murió");
		HordeSystem.OleadaActual = 0;
		GetTree().Paused = true;
		GameOver.Visible = true;
		Input.MouseMode = Input.MouseModeEnum.Visible;
	}

}
