
using Godot;
using System;

public partial class FishEnemy : CharacterBody3D
{
	[Export] protected float MaxHealth = 100f;

	[Export] protected float Speed = 4.7f;

	[Export] protected float ContactDamage = 45f;

	[Export] private int Value = 100;

	// Configuración de detección y evasión
	
	[Export] private float DetectionDistance = 2.0f;
	[Export] private float JumpVelocity = 4.5f;
	[Export] private float JumpCooldown = 0.6f;
	[Export] private float ObstacleHeight = 1.2f;
	[Export] private float DodgeDuration = 0.5f;

	protected float CurrentHealth;

	protected Player Player;

	private bool CanAttack = false;

	private Timer timer;

	private float JumpTimer = 0f;
	private float DodgeTimer = 0f;

	private Vector3 DodgeDirection = Vector3.Zero;

	public override void _Ready()
	{
		CurrentHealth = MaxHealth;

		timer = GetNode<Timer>("Cooldown");

		Player = GetTree().GetFirstNodeInGroup("player") as Player;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Player == null)
			return;

		float dt = (float)delta;

		if (!IsOnFloor())
		{
			Velocity += Vector3.Down *
				ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle() * dt;
		}

		if (JumpTimer > 0)
			JumpTimer -= dt;

		if (DodgeTimer > 0)
			DodgeTimer -= dt;

		MoveTowardsPlayer(delta);

		if (timer.TimeLeft == 0)
		{
			CanAttack = true;
		}
	}

	protected virtual void MoveTowardsPlayer(double delta)
	{
		// Dirección original hacia el jugador
		Vector3 targetPosition = Player.GlobalPosition;
		targetPosition.Y = GlobalPosition.Y;

		Vector3 direction = (targetPosition - GlobalPosition).Normalized();

		// Si está esquivando, utilizar la dirección lateral
		if (DodgeTimer > 0)
		{
			direction = DodgeDirection;
		}
		else
		{
			DetectObstacle(direction);
		}

		// Movimiento horizontal
		Velocity = new Vector3(
			direction.X * Speed,
			Velocity.Y,
			direction.Z * Speed
		);

		MoveAndSlide();

		// Rotar hacia el jugador
		Vector3 lookPosition = Player.GlobalPosition;
		lookPosition.Y = GlobalPosition.Y;

		if (GlobalPosition.DistanceSquaredTo(lookPosition) > 0.01f)
		{
			LookAt(lookPosition, Vector3.Up);
		}
	}

	
private void DetectObstacle(Vector3 direction)
{
	if (direction.LengthSquared() < 0.001f)
		return;

	direction = direction.Normalized();

	// Alturas de detección
	float[] heights = { 0.25f, 0.65f, 1.0f };

	bool obstacleDetected = false;

	Vector3 rayOrigin = Vector3.Zero;

	// Detectar obstáculos a distintas alturas
	foreach (float height in heights)
	{
		rayOrigin = GlobalPosition + Vector3.Up * height;

		Vector3 rayEnd = rayOrigin + direction * DetectionDistance;

		var query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
		query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

		var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);

		if (hit.Count == 0)
			continue;

		GodotObject collider = hit["collider"].AsGodotObject();

		// Ignorar jugador
		if (collider == Player ||
			(collider is Node node && node.IsInGroup("player")))
		{
			continue;
		}

		obstacleDetected = true;
		break;
	}

	if (!obstacleDetected)
		return;

	// Comprobar si existe espacio para saltar
	Vector3 upperOrigin = GlobalPosition + Vector3.Up * 1.6f;
	Vector3 upperEnd = upperOrigin + direction * DetectionDistance;

	var upperQuery = PhysicsRayQueryParameters3D.Create(upperOrigin, upperEnd);
	upperQuery.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

	var upperHit = GetWorld3D().DirectSpaceState.IntersectRay(upperQuery);

	bool spaceAbove = upperHit.Count == 0;

	// Priorizar salto
	if (spaceAbove && IsOnFloor() && JumpTimer <= 0)
	{
		Velocity = new Vector3(
			Velocity.X,
			JumpVelocity,
			Velocity.Z
		);

		JumpTimer = JumpCooldown;

		GD.Print("Salto de obstáculo");
	}
	else if (IsOnFloor())
	{
		TryDodge(direction);
	}
}


	
private void TryDodge(Vector3 direction)
{
	Vector3 right = new Vector3(direction.Z, 0, -direction.X);
	Vector3 left = -right;

	Vector3 rayOrigin = GlobalPosition + Vector3.Up * 0.5f;

	bool rightFree = IsDirectionFree(rayOrigin, right);
	bool leftFree = IsDirectionFree(rayOrigin, left);

	Vector3 toPlayer = Player.GlobalPosition - GlobalPosition;
	toPlayer.Y = 0;

	if (toPlayer.LengthSquared() > 0.001f)
		toPlayer = toPlayer.Normalized();

	if (rightFree && leftFree)
	{
		DodgeDirection = right.Dot(toPlayer) > left.Dot(toPlayer)
			? right
			: left;

		DodgeTimer = DodgeDuration;
	}
	else if (rightFree)
	{
		DodgeDirection = right;
		DodgeTimer = DodgeDuration;
	}
	else if (leftFree)
	{
		DodgeDirection = left;
		DodgeTimer = DodgeDuration;
	}
	else
	{
		DodgeTimer = 0;
		Velocity = new Vector3(0, Velocity.Y, 0);
	}
}


	private bool IsDirectionFree(Vector3 origin, Vector3 direction)
	{
		Vector3 end = origin + direction * DetectionDistance;

		var query = PhysicsRayQueryParameters3D.Create(origin, end);
		query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

		var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);

		return hit.Count == 0;
	}

	public void Attack(Player player)
	{
		if (CanAttack == true)
		{
			CanAttack = false;
			timer.Start();
			player.TakeDamage(ContactDamage);
			GD.Print("El jugador ha sido golpeado");
		}
	}

	private void ShowDamageText(float amount)
	{
		var scene = GD.Load<PackedScene>("res://Scenes/EfectsScenes/DamageText.tscn");

		DamageText damageText = scene.Instantiate<DamageText>();
		AddChild(damageText);

		damageText.Position = new Vector3(
			(float)GD.RandRange(-0.3, 0.3),
			(float)GD.RandRange(0.2, 0.6),
			-0.8f
		);

		damageText.Setup(amount);
	}

	public virtual void TakeDamage(float damage)
	{
		CurrentHealth -= damage;

		ShowDamageText(damage);

		GD.Print($"{Name} recibió {damage} de daño");

		if (CurrentHealth <= 0)
			Die();
	}

	protected void Die()
	{
		GD.Print("El pez murió.");
		Player.Points += 100;
		QueueFree();
	}
}
