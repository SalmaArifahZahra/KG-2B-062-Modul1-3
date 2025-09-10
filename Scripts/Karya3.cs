namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya3 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();

	private Primitif _primitif = new Primitif();

	private List<Vector2> segitigaSikuPoints = new List<Vector2>();
	private List<Vector2> trapesiumSikuPoints = new List<Vector2>();
	private List<Vector2> segitigaSamaKakiPoints = new List<Vector2>();
	private List<Vector2> trapesiumSamaKakiPoints = new List<Vector2>();
	private List<Vector2> circlePoints = new List<Vector2>();
	private List<Vector2> ellipsePoints = new List<Vector2>();

	
	public override void _Ready()
	{
		circlePoints.AddRange(
			_bentukDasar.Lingkaran(ScreenUtils.ToCartesian(180, -200), 60)
		);
		
		  ellipsePoints.AddRange(
			_bentukDasar.Ellips(ScreenUtils.ToCartesian(-250, -200), 120, 60)
		);
		
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
 	
		 segitigaSikuPoints.AddRange(
		_primitif.SegitigaSiku(ScreenUtils.ToCartesian(100, 100), 60, 60)
		);

		trapesiumSikuPoints.AddRange(
			_primitif.TrapesiumSiku(ScreenUtils.ToCartesian(-200, 100), 80, 120, 60)
		);

		segitigaSamaKakiPoints.AddRange(
			_primitif.SegitigaSamaKaki(ScreenUtils.ToCartesian(-200, -100), 80, 70)
		);

		trapesiumSamaKakiPoints.AddRange(
			_primitif.TrapesiumSamaKaki(ScreenUtils.ToCartesian(200, -100), 60, 120, 70)
		);
		
	
		QueueRedraw();
	}

	public override void _Process(double delta)
	{

		QueueRedraw(); // Redraw the scene
	}

	public override void _Draw()
	{
		DrawAxis();
		
		foreach (var p in circlePoints)
		DrawCircle(p, 2, Colors.Red);
		
		foreach (var p in ellipsePoints)
		DrawCircle(p, 2, Colors.Blue);
		
		foreach (var p in segitigaSikuPoints)
		DrawCircle(p, 2, Colors.Blue);

		foreach (var p in trapesiumSikuPoints)
			DrawCircle(p, 2, Colors.Red);

		foreach (var p in segitigaSamaKakiPoints)
			DrawCircle(p, 2, Colors.Green);

		foreach (var p in trapesiumSamaKakiPoints)
			DrawCircle(p, 2, Colors.Purple);
	}
	
	private void DrawAxis()
	{
		Vector2 center = new Vector2(ScreenUtils.ScreenWidth / 2f, ScreenUtils.ScreenHeight / 2f);
		// Sumbu X
		DrawLine(new Vector2(0, center.Y), new Vector2(ScreenUtils.ScreenWidth, center.Y), Colors.Blue, 2);
		// Sumbu Y
		DrawLine(new Vector2(center.X, 0), new Vector2(center.X, ScreenUtils.ScreenHeight), Colors.Blue, 2);
	}
	

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		base._ExitTree();
	}	
	
	
}	
