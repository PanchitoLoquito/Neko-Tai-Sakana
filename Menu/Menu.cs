using Godot;
using System;

public partial class Menu : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetTree().Paused = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _on_start_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/MapsScenes/hm_puerto_abandonado_game.tscn");
	}

	public void _on_exit_pressed()
	{
		GetTree().Quit();
	}
}
