using Godot;
using System;


public class FireballMagic : Magic
{
	public override string Name => "Bola de Fuego";

	public override float Cooldown => 1.5f;


	public override void Cast(Player player)
	{
		if (player.SpellSpawn == null)
		{
			GD.PrintErr("ERROR: Player no tiene SpellSpawn asignado");
			return;
		}


		PackedScene scene = GD.Load<PackedScene>("res://Scenes/MagicsScenes/fireball_projectile.tscn");


		if (scene == null)
		{
			GD.PrintErr("ERROR: No se encontró FireballProjectile.tscn");
			return;
		}


		Node3D fireball = scene.Instantiate<Node3D>();


		player.GetTree()
			.CurrentScene
			.AddChild(fireball);


		fireball.GlobalTransform =
	player.SpellSpawn.GlobalTransform;



var projectile = fireball as FireballProjectile;


Vector3 shootDirection =
	-player.GetNode<Camera3D>("Camera3D")
	.GlobalTransform.Basis.Z;


	projectile.SetDirection(shootDirection);


		GD.Print("Bola de fuego creada");
	}
}
