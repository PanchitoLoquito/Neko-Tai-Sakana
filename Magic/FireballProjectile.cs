using Godot;
using System;

public partial class FireballProjectile : Area3D
{
	[Export] private float Speed = 10f;

	[Export] private float Damage = 50f;


	private Vector3 direction;

	private Timer _timer;



	public override void _Ready()
	{
		_timer = GetNode<Timer>("Timer");

		_timer.Timeout += OnLifetimeFinished;
		_timer.Start();


		BodyEntered += OnBodyEntered;
		AreaEntered += OnAreaEntered;
	}



	public void SetDirection(Vector3 newDirection)
	{
		direction = newDirection.Normalized();
	}



	public override void _PhysicsProcess(double delta)
	{
		GlobalPosition += direction * Speed * (float)delta;
	}



	private void OnBodyEntered(Node3D body)
	{
		if (body is FishEnemy FishEnemy)
    	{
        	FishEnemy.TakeDamage(Damage);
			DestroyProjectile();
        	return;
    	}
		DestroyProjectile();
	}



	private void OnAreaEntered(Area3D area)
	{
		if (!area.IsInGroup("DetectionArea"))
		{
			DestroyProjectile();
		}
	}



	private void OnLifetimeFinished()
	{
		DestroyProjectile();
	}



	private void DestroyProjectile()
	{
		QueueFree();
	}
}
