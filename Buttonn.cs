using Godot;
using System;

public partial class Buttonn : Godot.Button
{
	public static int counter = 0;
	public static bool stopit = false;
	public static bool wtf = false;
	public static int ss = 0;
	public static bool GRRRR = false;
	public static bool meow = false;
	private RandomNumberGenerator e = new RandomNumberGenerator();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		e.Randomize();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	public void push()
	{
		GD.Print("e");
		if(wtf == false && ss <= 5 && !meow)
		{
		counter++;
		if(counter == 100)
		{ 
			stopit = true;
		}else if(counter == 110)
		{
			stopit = false;
			wtf = true;
		}else if(counter == 140)
		{
			GRRRR = false;
		}
		if(counter > 150 && counter < 161)
		{
			meow = true;
		}else
		{
			meow = false;
		}
		}else if(ss <= 5 || meow){
			this.SetPosition(new Vector2(e.RandiRange(100,500),e.RandiRange(100,500)));
			ss++;
		}else
		{
			GRRRR = true;
			wtf = false;
			ss = 0;
		}
	}
}
