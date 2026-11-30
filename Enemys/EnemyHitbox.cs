using Godot;
using System;

public partial class EnemyHitbox : Area3D
{
	private FishEnemy fishenemy;

	public override void _Ready()
	{
		fishenemy = GetParent<FishEnemy>();
	}

	public override void _PhysicsProcess(double delta)
    {
        // Escanea todos los cuerpos que están tocando el área en este frame
        foreach (Node3D body in GetOverlappingBodies())
        {
            if (body is Player player)
            {
                fishenemy.Attack(player); 
                break; // Terminamos el bucle porque ya encontramos al jugador
            }
		}
	}
}
