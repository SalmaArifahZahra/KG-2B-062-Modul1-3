using Godot;
using System;
using System.Collections.Generic;

public partial class Karyas : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	Primitif prim = new Primitif();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); 
		QueueRedraw();

	}

	public override void _Draw()
	{

		//MyPersegi();
		DrawAxis();  
		
	 Vector2 screenSize = GetViewportRect().Size;

		Vector2 topLeft = new Vector2(screenSize.X / 4, screenSize.Y / 4);
		Vector2 topRight = new Vector2(3 * screenSize.X / 4, screenSize.Y / 4);
		Vector2 bottomLeft = new Vector2(screenSize.X / 4, 3 * screenSize.Y / 4);
		Vector2 bottomRight = new Vector2(3 * screenSize.X / 4, 3 * screenSize.Y / 4);


		var square = prim.Persegi(-50, -50, 100);
		var styledSquare = prim.ApplyLineStyle(square, LineStyle.Solid);
		foreach (var p in styledSquare)
			DrawPixel(p + topLeft, Colors.Red);


		var line = prim.LineBresenham(0, 0, 120, 60);
		var styledLine = prim.ApplyLineStyle(line, LineStyle.Dotted);
		foreach (var p in styledLine)
			DrawPixel(p + topRight, Colors.Green);

		var trap = prim.TrapesiumSiku(new Vector2(-60, 0), 60, 120, 80);
		var styledTrap = prim.ApplyLineStyle(trap, LineStyle.Dashed);
		foreach (var p in styledTrap)
			DrawPixel(p + bottomLeft, Colors.Blue);


		var segitiga = prim.SegitigaSamaKaki(new Vector2(-60, 0), 120, 100);
		var styledSegitiga = prim.ApplyLineStyle(segitiga, LineStyle.DashDot);
		foreach (var p in styledSegitiga)
			DrawPixel(p + bottomRight, Colors.Yellow);

	}
	
	 private void DrawPixel(Vector2 pos, Color color)
	{
		DrawRect(new Rect2(pos, new Vector2(1, 1)), color);
	}
	
	
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);
		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Blue, 2);
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Blue, 2);
	}

	
	private void MyPersegi()
	{
		var persegi1 = _bentukDasar.Persegi(100, 100, 50); 
		GraphicsUtils.PutPixelAll(this, persegi1, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);

		var persegipanjang1 = _bentukDasar.PersegiPanjang(200, 150, 80, 40); 
		GraphicsUtils.PutPixelAll(this, persegipanjang1, GraphicsUtils.DrawStyle.StripStrip, ColorUtils.ColorStorage(3), 3, 2);
	}
}
