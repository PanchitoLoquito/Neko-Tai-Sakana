using Godot;
using System;

public partial class SwordfishHitbox : Area3D
{
	private SwordfishEnemy swordfishenemy;

	public override void _Ready()
	{
		swordfishenemy = GetParent<SwordfishEnemy>();
	}

	public override void _PhysicsProcess(double delta)
    {
        // Escanea todos los cuerpos que están tocando el área en este frame
        foreach (Node3D body in GetOverlappingBodies())
        {
            if (body is Player player)
            {
                swordfishenemy.Attack(player); 
                break; // Terminamos el bucle porque ya encontramos al jugador
            }
		}
	}
}
