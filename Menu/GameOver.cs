using Godot;
using System;

public partial class GameOver : PanelContainer
{
	public string user;
	public string pass;
	private Label Points;
	private LoginController loginController;
	private HordeSystem HordeSystem;
	private Player Player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		HordeSystem = GetNode<HordeSystem>("/root/HordeSystem") as HordeSystem;
		Points = GetNode<Label>("MarginContainer/VBoxContainer/Label");
		loginController = GetNode<LoginController>("LoginController");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Player = GetTree().GetFirstNodeInGroup("player") as Player;
		Points.Text = $"Game Over \n Puntos Obtenidos: \n{Player.Points.ToString()}";
	}

	public void _on_exit_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/MenuScene/Menu.tscn");
	}

	public async void _on_submit_pressed()
	{
		GD.Print("BOTON SUBMIT PRESIONADO");

		user = GetNode<LineEdit>(
			"MarginContainer/VBoxContainer/UserLine"
		).Text;

		pass = GetNode<LineEdit>(
			"MarginContainer/VBoxContainer/PassLine"
		).Text;

		if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
		{
			GD.PrintErr("Completa el usuario y la contraseña.");
			return;
		}

		if (loginController == null)
		{
			GD.PrintErr("No se encontró LoginController.");
			return;
		}

		// ==========================================
		// INICIAR LOGIN O REGISTRO
		// ==========================================

		await loginController.IniciarSesion(user, pass);

		// Comprobar si fue exitoso
		if (!loginController.LoginExitoso)
		{
			GD.PrintErr(loginController.MensajeLogin);
			return;
		}

		GD.Print("LOGIN / REGISTRO EXITOSO");

		// ==========================================
		// TRANSFERIR DATOS DE LA PARTIDA ACTUAL
		// ==========================================

		loginController.PuntosJugador = Player.Points;
		loginController.HordaJugador = HordeSystem.OleadaActual;

		// ==========================================
		// GUARDAR PROGRESO EN MARIADB
		// ==========================================

		await loginController.GuardarProgreso();

		GD.Print("PARTIDA GUARDADA CORRECTAMENTE");
	}

}
