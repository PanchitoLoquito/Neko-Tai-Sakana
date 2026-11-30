using Godot;
using System;

public partial class SwordfishEnemy : CharacterBody3D
{
	[Export] protected float MaxHealth = 100f;

	[Export] protected float Speed = 5.5f;

	[Export] protected float ContactDamage = 50f;

	[Export] private int Value = 125;

	protected float CurrentHealth;

	protected Player Player;

	private bool CanAttack = false;

	private Timer timer;

	public override void _Ready()
	{
		CurrentHealth = MaxHealth;
		timer = GetNode<Timer>("Cooldown");
		Player = GetTree().GetFirstNodeInGroup("player") as Player;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Player == null)
		{
		return;
		}
		
		 float dt = (float)delta;
		
		if (!IsOnFloor())
		{
			Velocity += Vector3.Down * ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle() * dt;
		}
		MoveTowardsPlayer(delta);

		if (timer.TimeLeft == 0)
		{
			CanAttack = true;
		}
	}

	protected virtual void MoveTowardsPlayer(double delta)
	{
		// Ignorar la altura del jugador
		Vector3 targetPosition = Player.GlobalPosition;
		targetPosition.Y = GlobalPosition.Y;

		Vector3 direction = (targetPosition - GlobalPosition).Normalized();

		Velocity = new Vector3(
			direction.X * Speed,
			Velocity.Y,
			direction.Z * Speed
		);

		MoveAndSlide();

		// Mirar al jugador solo en el plano horizontal
		LookAt(targetPosition, Vector3.Up);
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

		damageText.Position = new Vector3((float)GD.RandRange(-0.3, 0.3), (float)GD.RandRange(0.2, 0.6), -0.8f);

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
		GD.Print("El pez espada murió.");
		Player.Points += 100;
		QueueFree();
	}
}
