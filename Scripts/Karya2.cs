namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Karya2 : Node2D
{
	private Primitif _primitif = new Primitif();
	private BentukDasar _bentukDasar = new BentukDasar();

	private List<Vector2> segiEnamPoints;
	private List<Vector2> segitigaKiriPoints;
	private List<Vector2> segitigaKananPoints;
	private List<Vector2> belahKetupatAtasPoints;
	private List<Vector2> belahKetupatBawahPoints;

	public override void _Ready()
	{
		_primitif = new Primitif();
		ScreenUtils.Initialize(GetViewport());

		float sizeSegienam = 60;
		float alasSegitiga = sizeSegienam;
		float tinggiSegitiga = (Mathf.Sqrt(3f) / 2f) * sizeSegienam;
		
		float offsetX = 20; 
		float offsetY = 10;
		

		Vector2 posisiTengah = new Vector2(400, 200);


		Vector2 titikKiri = new Vector2(posisiTengah.X - sizeSegienam/2 - offsetX, 
										posisiTengah.Y + offsetY);


		Vector2 titikKanan = new Vector2(posisiTengah.X + sizeSegienam/2 + offsetX, 
										 posisiTengah.Y + offsetY + 60);
		
	; 
		segitigaKiriPoints = _primitif.SegitigaSamaKaki(titikKiri, (int)alasSegitiga, (int)tinggiSegitiga);
		segitigaKiriPoints = RotatePoints(segitigaKiriPoints, titikKiri, 90);


		segitigaKananPoints = _primitif.SegitigaSamaKaki(titikKanan, (int)alasSegitiga, (int)tinggiSegitiga);
		segitigaKananPoints = RotatePoints(segitigaKananPoints, titikKanan, 270);


		float jarakHex = (Mathf.Sqrt(3f) / 2f) * sizeSegienam;
		Vector2 posisiSegienam = new Vector2(posisiTengah.X, posisiTengah.Y + tinggiSegitiga + jarakHex);

		segiEnamPoints = _primitif.SegiEnam(posisiSegienam, sizeSegienam);
		segiEnamPoints = RotatePoints(segiEnamPoints, posisiSegienam, 30);

		Vector2 posisiBelahTengah = new Vector2(posisiTengah.X - 5, posisiTengah.Y + 10);
		belahKetupatAtasPoints = _primitif.BelahKetupat(posisiBelahTengah, 100, 40);
		QueueRedraw();
	}

	private List<Vector2> RotatePoints(List<Vector2> points, Vector2 center, float angleDegrees)
	{
		List<Vector2> rotated = new List<Vector2>();
		float angle = Mathf.DegToRad(angleDegrees);

		foreach (var p in points)
		{
			float dx = p.X - center.X;
			float dy = p.Y - center.Y;

			float xNew = dx * Mathf.Cos(angle) - dy * Mathf.Sin(angle);
			float yNew = dx * Mathf.Sin(angle) + dy * Mathf.Cos(angle);

			rotated.Add(new Vector2(xNew + center.X, yNew + center.Y));
		}

		return rotated;
	}

	public override void _Draw()
	{

		GraphicsUtils.PutPixelAll(this, segiEnamPoints, color: ColorUtils.ColorStorage(2));
		DrawPolygon(belahKetupatAtasPoints.ToArray(), new Color[] { Colors.Red });



		GraphicsUtils.PutPixelAll(this, segitigaKiriPoints, color: ColorUtils.ColorStorage(3));
		GraphicsUtils.PutPixelAll(this, segitigaKananPoints, color: ColorUtils.ColorStorage(3));
		
		
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		base._ExitTree();
	}
}
