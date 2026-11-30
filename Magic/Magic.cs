using Godot;
using System;


public abstract class Magic
{

	public abstract string Name { get; }


	public abstract float Cooldown { get; }



	public abstract void Cast(Player player);

}
