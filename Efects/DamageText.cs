using Godot;
using System;

public partial class DamageText : Area3D
{

	private Timer _timer;
    private Label3D _label;

    public override void _Ready()
    {
        _timer = GetNode<Timer>("TextTimer");
        _label = GetNode<Label3D>("Label3D");
    }

    public void Setup(float damageAmount)
    {

		if(GodotObject.IsInstanceValid(this))
		{
			// Asigna el texto con el guion y el valor del daño
			_label.Text = $"-{damageAmount}";
			_timer.Start();
		}
    }

	public override void _Process(double delta)
	{
		if(GodotObject.IsInstanceValid(_timer))
		{
			if(_timer.TimeLeft == 0)
			{
				QueueFree();
			}
		}
	}

}
