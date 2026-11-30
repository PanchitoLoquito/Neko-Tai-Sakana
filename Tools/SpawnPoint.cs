using Godot;
using System;

public partial class SpawnPoint : Area3D
{
	private bool enemy_move = true;

	private Timer timer;

	public int cola_fish { get; private set; }

	public int cola_swordfish { get; private set; }

	private PackedScene fish = GD.Load<PackedScene>("res://Scenes/EnemysScenes/FishEnemy.tscn");

	private PackedScene swordfish = GD.Load<PackedScene>("res://Scenes/EnemysScenes/SwordfishEnemy.tscn");

	public override void _Ready()
	{
		timer = GetNode<Timer>("CooldownSpawn");
		BodyExited += OnBodyExited;
	}

	
	public override void _Process(double delta)
	{
		if (cola_fish > 0 && enemy_move == true && timer.IsStopped())
		{
			Aparecer_Fish();
			cola_fish -= 1;
			enemy_move = false;
			timer.Start();
		}

		if (cola_swordfish > 0 && enemy_move == true && timer.IsStopped())
		{
			Aparecer_SwordFish();
			cola_fish -= 1;
			enemy_move = false;
			timer.Start();
		}
	}

	public void Aparecer_Fish()
	{
		CharacterBody3D FishEnemy = fish.Instantiate<CharacterBody3D>();
		GetTree().CurrentScene.AddChild(FishEnemy);
		FishEnemy.GlobalPosition = this.GlobalPosition;
	}

	public void Aparecer_SwordFish()
	{
		CharacterBody3D SwordfishEnemy = swordfish.Instantiate<CharacterBody3D>();
		GetTree().CurrentScene.AddChild(SwordfishEnemy);
		SwordfishEnemy.GlobalPosition = this.GlobalPosition;
	}

	private void OnBodyExited(Node3D body)
	{
		if (body.IsInGroup("Enemy"))
    	{
        	enemy_move = true;
    	}
	}
}
