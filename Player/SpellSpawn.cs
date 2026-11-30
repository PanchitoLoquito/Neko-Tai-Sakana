using Godot;
using System;

public partial class SpellSpawn : Marker3D
{

	[Export] private float ForwardOffset = 1.5f;



	public Vector3 GetSpawnPosition()
	{
		return GlobalPosition 
			 + (-GlobalBasis.Z * ForwardOffset);
	}



	public Transform3D GetSpawnTransform()
	{
		return new Transform3D(
			GlobalBasis,
			GetSpawnPosition()
		);
	}
}
