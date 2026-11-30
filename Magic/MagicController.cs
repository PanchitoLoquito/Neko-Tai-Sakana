using Godot;
using System;

public partial class MagicController : Node
{
	public Magic currentMagic { get; private set; } 


	public float cooldownTimer = 0;


	public override void _Process(double delta)
	{
		if (cooldownTimer > 0)
		{
			cooldownTimer -= (float)delta;
		}
	}


	public void EquipMagic(Magic magic)
	{
		currentMagic = magic;


		GD.Print(
			"Magia equipada: " + currentMagic.Name
		);
	}



	public void Cast(Player player)
	{
		if (currentMagic == null)
			return;


		if (cooldownTimer > 0)
			return;



		currentMagic.Cast(player);


		cooldownTimer = currentMagic.Cooldown;
	}
}
