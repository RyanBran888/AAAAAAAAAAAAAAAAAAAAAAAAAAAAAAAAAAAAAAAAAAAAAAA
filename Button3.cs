using Godot;
using System;

public partial class Button3 : Godot.Button
{
	public static int count = 0;
	public int pOne = -1000;
	public int pTwo = -2000;
	public int pThree = -3000;
	public int pFour = -4000;
	public int pFive = -5000;
	public int pSix = -6000;
	public int pSeven = -7000;
	public int pEight = -8000;
	public int pNine = -9000;
	public int aps = 0;
	public int countNum = 1;
	public Button zero;
	public Button one;
	public Button two;
	public Button three;
	public Button four;
	public Button five;
	public Button six;
	public Button seven;
	public Button eight;
	public Button nine;
	public Button win;
	public bool winn = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready() 
	{
		zero = GetNode<Button>("../Button2");
		one = GetNode<Button>("../Button3");
		two = GetNode<Button>("../Button4");
		three = GetNode<Button>("../Button5");
		four = GetNode<Button>("../Button6");
		five = GetNode<Button>("../Button7");
		six = GetNode<Button>("../Button8");
		seven = GetNode<Button>("../Button9");
		eight = GetNode<Button>("../Button10");
		nine = GetNode<Button>("../Button11");
		win = GetNode<Button>("../Button12");
		zero.Visible = false;
		one.Visible = false;
		two.Visible = false;
		three.Visible = false;
		four.Visible = false;
		five.Visible = false;
		six.Visible = false;
		seven.Visible = false;
		eight.Visible = false;
		nine.Visible = false;
		win.Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	} 
	public void push()
	{
		count -= countNum;
		if(count == -20)
		{
			this.Icon = (Texture2D)GD.Load("res://aga 3.png");
		}else if(count == -40)
		{
			this.Icon = (Texture2D)GD.Load("res://aga 2.png");
		}else if(count == -60)
		{
			this.Icon = (Texture2D)GD.Load("res://aga 4.png");
		}else if(count == -80)
		{
			this.Icon = (Texture2D)GD.Load("res://aga 57.png");
			zero.Visible = true;
			one.Visible = true;
			two.Visible = true;
			three.Visible = true;
			four.Visible = true;
			five.Visible = true;
			six.Visible = true;
			seven.Visible = true;
			eight.Visible = true;
			nine.Visible = true;
			win.Visible = true;
		}
	}
	public void dubClick()
	{
		if(count <= -100)
		{
			count += 100;
			countNum = 2;
			zero.Visible = false;
		}
	}
	public void agaOne()
	{
		if(count <= pOne)
		{
			count -= pOne;
			aps--;
			pOne -= 200;
			one.Text = "Aga Clicker #1 \n (-1 aps) \n Agas: " + pOne;
		}
	}
		public void agaTwo()
	{
		if(count <= pTwo)
		{
			count -= pTwo;
			aps -= 2;
			pTwo -= 200;
			two.Text = "Aga Clicker #2 \n (-2 aps) \n Agas: " + pTwo;
		}
	}
			public void agaThree()
	{
		if(count <= pThree)
		{
			count -= pThree;
			aps -= 3;
			pThree -= 200;
			three.Text = "Aga Clicker #3 \n (-3 aps) \n Agas: " + pThree;
		}
	}
				public void agaFour()
	{
		if(count <= pFour)
		{
			count -= pFour;
			aps -= 4;
			pFour -= 200;
			four.Text = "Aga Clicker #4 \n (-4 aps) \n Agas: " + pFour;
		}
	}			public void agaFive()
	{
		if(count <= pFive)
		{
			count -= pFive;
			aps -= 5;
			pFive -= 200;
			five.Text = "Aga Clicker #5 \n (-5 aps) \n Agas: " + pFive;
		}
	}
				public void agaSix()
	{
		if(count <= pSix)
		{
			count -= pSix;
			aps -= 6;
			pSix -= 200;
			six.Text = "Aga Clicker #6 \n (-6 aps) \n Agas: " + pSix;
		}
	}
				public void agaSeven()
	{
		if(count <= pSeven)
		{
			count -= pSeven;
			aps -= 7;
			pSeven -= 200;
			seven.Text = "Aga Clicker #7 \n (-7 aps) \n Agas: " + pSeven;
		}
	}
				public void agaEight()
	{
		if(count <= pEight)
		{
			count -= pEight;
			aps -= 8;
			pEight -= 200;
			eight.Text = "Aga Clicker #8 \n (-8 aps) \n Agas: " + pEight;
		}
	}
				public void agaNine()
	{
		if(count <= pNine)
		{
			count -= pNine;
			aps -= 9;
			pNine -= 200;
			nine.Text = "Aga Clicker #9 \n (-9 aps) \n Agas: " + pNine;
		}
	}
				public void freeHim()
	{
				if(count <= -1000000)
				{
					count += 1000000;
					winn = true;
				}
	}
}
