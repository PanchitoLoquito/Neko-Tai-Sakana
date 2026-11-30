using Godot;
using System;

public partial class Interfaz : Control
{
	private ProgressBar BarraVida;
	private ProgressBar BarraCooldown;
	private Label Oleada;
	private Label Points;
	private Player Player;
	private MagicController MagicController;
	private HordeSystem HordeSystem;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BarraCooldown = GetNode<ProgressBar>("MarginContainer4/ProgressBar");
		Oleada = GetNode<Label>("MarginContainer/Label");
		Points = GetNode<Label>("MarginContainer3/Label");
		BarraVida = GetNode<ProgressBar>("MarginContainer2/ProgressBar");
		HordeSystem = GetNode<HordeSystem>("/root/HordeSystem") as HordeSystem;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Player = GetTree().GetFirstNodeInGroup("player") as Player;
		MagicController = Player.GetNode<MagicController>("MagicController");
		BarraCooldown.MaxValue = MagicController.currentMagic.Cooldown;

		if (MagicController.cooldownTimer > 0)
		{
			BarraCooldown.Visible = true;
			BarraCooldown.Value = MagicController.cooldownTimer;
		}
		else
		{
			BarraCooldown.Visible = false;
		}

		BarraVida.Value = Player.CurrentHealth;
		Oleada.Text = HordeSystem.OleadaActual.ToString();
		Points.Text = Player.Points.ToString();
	}
}
