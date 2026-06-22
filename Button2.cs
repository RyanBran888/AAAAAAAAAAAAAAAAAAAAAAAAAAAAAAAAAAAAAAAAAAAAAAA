using Godot;
using System;

public partial class Button2 : Godot.Button
{
	private bool r = true;
	public static int gagas = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Buttonn.meow == true || r == false)
		{
			this.Visible = true;
			r = false;
		}
	}
	public void p()
	{
		gagas++;
		if(gagas == 25)
		{
		GetTree().ChangeSceneToFile("res://2.tscn");
		}
	}
}
