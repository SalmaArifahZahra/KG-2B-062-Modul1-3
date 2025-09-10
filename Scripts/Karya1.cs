namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Karya1 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();
	
	private Primitif _primitif = new Primitif();
	//private List<Vector2> linePoints;
	private List<Vector2> circlePoints = new List<Vector2>();
	private List<Vector2> ellipsePoints = new List<Vector2>();


	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); 
		
		_primitif = new Primitif();
		
		circlePoints.AddRange(
			_bentukDasar.Lingkaran(ScreenUtils.ToCartesian(150, -100), 60)
		);
		
		  ellipsePoints.AddRange(
			_bentukDasar.Ellips(ScreenUtils.ToCartesian(-200, -100), 120, 60)
		);
		//linePoints = GambarGarisLineDDA(100, 150, 200, 250);
		
		QueueRedraw();
		
	}

	public override void _Draw()
	{
		MarginPixel();
		MyPersegi();
		DrawAxis();                
		DrawLimitQuadrant1();
		DrawAbsoluteQuadrant1();
		DrawExponentialQuadrant1();
		
		Line(120, 200, 200, 150);
		
		// lineDDA
		//foreach (var p in linePoints)
		//{
			//DrawCircle(p, 1, Colors.Red);
		//}
		
		 //  lingkaran
		foreach (var p in circlePoints)
		DrawCircle(p, 2, Colors.Red);
		
		// ellips
		foreach (var p in ellipsePoints)
		DrawCircle(p, 2, Colors.Blue);
	
	}
	
	// Fungsi Garis mengguanakan LineDDA
	public List<Vector2> GambarGarisLineDDA(int x0, int y0, int x1, int y1)
	{
		List<Vector2> res = new List<Vector2>();
		int dx = x1 - x0;
		int dy = y1 - y0;
		int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
		double xInc = dx / (double)steps;
		double yInc = dy / (double)steps;
		double x = x0;
		double y = y0;

		for (int i = 0; i <= steps; i++)
		{
			res.Add(new Vector2((float)Math.Round(x), (float)Math.Round(y)));
			x += xInc;
			y += yInc;
		}
		return res;
	}
	
	// Garis dg Line DDA Cara Algoritma
	private void Line(int x0, int y0, int x1, int y1)
	{
		double dy = y1 - y0;
		double dx = x1 - x0;
		double m = dy / dx;    
		double y = y0;

		for (int x = x0; x <= x1; x++)
		{
			DrawCircle(new Vector2(x, (int)Math.Round(y)), 1, Colors.Blue);
			y += m; 
		}
	}
	
	// Garis dg Bresenham
	private void MidpointLine(int x0, int y0, int x1, int y1)
	{
		int dx = x1 - x0;
		int dy = y1 - y0;
		int d = 2 * dy - dx;
		int incrE = 2 * dy;
		int incrNE = 2 * (dy - dx);

		int x = x0;
		int y = y0;

		while (x < x1)
		{
			if (d <= 0)
			{
				d += incrE;
				x++;
			}
			else
			{
				d += incrNE;
				x++;
				y++;
			}
			DrawCircle(new Vector2(x, y), 1, Colors.Yellow);
		}
	}
	
	// Garis untuk setiap menetapka kuadran
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);
		// Sumbu X
		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Blue, 2);
		// Sumbu Y
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Blue, 2);
	}
	
	// Gambar Line dg rumus eksponensial
	private void DrawExponentialQuadrant1()
	{
		for (int x = 0; x <= 50; x++)
		{
			float y = (float)Math.Exp(x * 0.1); 
			var point = ScreenUtils.ToCartesian(x * 10, y);
			DrawCircle(point, 2, Colors.Green);
		}
	}
	
	// Gambar Line dg rumus Limit
	private void DrawLimitQuadrant1()
	{
		for (int x = 1; x <= 50; x++) 
		{
			float y = 50f / x; 
			var point = ScreenUtils.ToCartesian(x * 10, y * 10);
			DrawCircle(point, 2, Colors.Black);
		}
	}
	
	// Gambar Line dg rumus absolute
	private void DrawAbsoluteQuadrant1()
	{
		for (int x = 0; x <= 50; x++)
		{
			float y = Math.Abs(x); 
			var point = ScreenUtils.ToCartesian(x * 10, y);
			DrawCircle(point, 2, Colors.Red);
		}
	}

	private void MyPersegi()
	{
		var persegi1 = _bentukDasar.Persegi(100, 100, 50); 
		GraphicsUtils.PutPixelAll(this, persegi1, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);

		var persegipanjang1 = _bentukDasar.PersegiPanjang(200, 150, 80, 40); 
		GraphicsUtils.PutPixelAll(this, persegipanjang1, GraphicsUtils.DrawStyle.StripStrip, ColorUtils.ColorStorage(3), 3, 2);
	}

	private void MarginPixel()
	{
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
	
	
} 
