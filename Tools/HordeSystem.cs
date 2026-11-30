using Godot;
using System;

public partial class HordeSystem : Node
{
	public int OleadaActual { get; set; }
	private int CantidadEnemigos;
	private int FishOleada;
	private int SwordfishOleada;

	private bool EsperandoOleada = false;

	private Timer timer;
	private int Player;

	private RandomNumberGenerator rng = new RandomNumberGenerator();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		int CantidadEnemigos = GetTree().GetNodesInGroup("Enemy").Count;
		Player = GetTree().GetNodesInGroup("player").Count;
		if (Player != 0)
		{
			rng.Randomize();

			if (!GodotObject.IsInstanceValid(timer))
			{
				GD.Print("Se crea el timer");
				timer = new Timer();
				GetTree().CurrentScene.AddChild(timer);

				timer.WaitTime = 3.0f;
				timer.OneShot = true;
			}

			if (CantidadEnemigos == 0 && EsperandoOleada == false && timer.IsStopped() == true)
			{
				GD.Print("Entro al if");
				EsperandoOleada = true;
				timer.Start();
			}
			if (timer.TimeLeft == 0 && EsperandoOleada == true)
			{
				OleadaActual += 1;
				GD.Print($"Hay {CantidadEnemigos} enemigos");
				int FishOleada = 10 + (int)(5 * Mathf.Pow(OleadaActual, 1.5f));
				RepartirFish(FishOleada);

				if (OleadaActual >= 3)
				{
					int SwordfishOleada = 3 + (int)(2 * Mathf.Pow(OleadaActual, 1.3f));
					RepartirSwordfish(SwordfishOleada);
				}

				GD.Print($"Oleada: {OleadaActual}");
				EsperandoOleada = false;
			}
		}
		else
		{
			if(GodotObject.IsInstanceValid(timer))
			{
				timer.QueueFree();
				timer = null;
			}
		}
	}

	public void RepartirFish(int FishOleada)
	{
		var Spawners = GetTree().GetNodesInGroup("SpawnPoints");

		for (int i = 0; i < Spawners.Count; i++)
		{
    		int cantidad = i == Spawners.Count - 1
        		? FishOleada
        		: rng.RandiRange(0, FishOleada / 2);

    		Spawners[i].Set("cola_fish", cantidad);
    		FishOleada -= cantidad;
		}
	}

	public void RepartirSwordfish(int FishOleada)
	{
		var Spawners = GetTree().GetNodesInGroup("SpawnPoints");

		for (int i = 0; i < Spawners.Count; i++)
		{
    		int cantidad = i == Spawners.Count - 1
        		? SwordfishOleada
        		: rng.RandiRange(0, SwordfishOleada / 2);

    		Spawners[i].Set("cola_swordfish", cantidad);
    		SwordfishOleada -= cantidad;
		}
	}
}
