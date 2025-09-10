namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class BentukDasar: RefCounted, IDisposable
{
	private Primitif _primitif = new Primitif();
	
	public List<Vector2> Margin(){
		return CheckPrimitifAndCall(() => _primitif.Margin());
	}    
	public List<Vector2> Persegi(float x, float y, float ukuran)
	{
		return CheckPrimitifAndCall(() => _primitif.Persegi(x, y, ukuran));
	}

	public List<Vector2> PersegiPanjang(float x, float y, float panjang, float lebar)
	{
		return CheckPrimitifAndCall(() => _primitif.PersegiPanjang(x, y, panjang, lebar));
	}


	public List<Vector2> SegitigaSiku(Vector2 titikAwal, int alas, int tinggi)
	{
		return CheckPrimitifAndCall(() => _primitif.SegitigaSiku(titikAwal, alas, tinggi));
	}

	public List<Vector2> TrapesiumSiku(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	{
		return CheckPrimitifAndCall(() => _primitif.TrapesiumSiku(titikAwal, panjangAtas, panjangBawah, tinggi));
	}

	//public List<Vector2> TrapesiumSamaKaki(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	//{
		//return CheckPrimitifAndCall(() => _primitif.TrapesiumSamaKaki(titikAwal, panjangAtas, panjangBawah, tinggi));
	//}

	public List<Vector2> JajarGenjang(Vector2 titikAwal, int alas, int tinggi, int jarakBeda)
	{
		return CheckPrimitifAndCall(() => _primitif.JajarGenjang(titikAwal, alas, tinggi, jarakBeda));
	}

	// New Circle and Ellipse Methods
	public List<Vector2> Lingkaran(Vector2 titikAwal, int radius)
	{
		 return CheckPrimitifAndCall(() =>
			_primitif.CircleMidPoint((int)titikAwal.X, (int)titikAwal.Y, radius)
		);
	}

	public List<Vector2> Ellips(Vector2 titikAwal, int rx, int ry)
	{
		return CheckPrimitifAndCall(() =>
			_primitif.EllipseMidpoint((int)titikAwal.X, (int)titikAwal.Y, rx, ry)
		);
	}



	private List<Vector2> CheckPrimitifAndCall(Func<List<Vector2>> action)
	{
		List<Vector2> checkResult = NodeUtils.CheckPrimitif(_primitif);
		if (checkResult != null) return checkResult;
		return action();
	}

	public List<Vector2> Polygon(List<Vector2> points)
	{
		List<Vector2> checkResult = NodeUtils.CheckPrimitif(_primitif);
		if (checkResult != null) return checkResult;

		List<Vector2> polygonPoints = new List<Vector2>();
		for (int i = 0; i < points.Count; i++)
		{
			int nextIndex = (i + 1) % points.Count; // Wrap around to the first point for the last line
			polygonPoints.AddRange(_primitif.LineBresenham(points[i].X, points[i].Y, points[nextIndex].X, points[nextIndex].Y));
		}
		return polygonPoints;
	}

	public new void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}
	
	public List<Vector2> CircleMidPoint(int xCenter, int yCenter, int radius)
	{
		List<Vector2> points = new List<Vector2>();
		int x = 0;
		int y = radius;
		int d = 1 - radius;

		CirclePlotPoints(xCenter, yCenter, x, y, points);

		while (x < y)
		{
			x++;
			if (d < 0)
			{
				d += 2 * x + 1;
			}
			else
			{
				y--;
				d += 2 * (x - y) + 1;
			}
			CirclePlotPoints(xCenter, yCenter, x, y, points);
		}

		return points;
	}

	private void CirclePlotPoints(int xCenter, int yCenter, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(xCenter + x, yCenter + y));
		points.Add(new Vector2(xCenter - x, yCenter + y));
		points.Add(new Vector2(xCenter + x, yCenter - y));
		points.Add(new Vector2(xCenter - x, yCenter - y));
		points.Add(new Vector2(xCenter + y, yCenter + x));
		points.Add(new Vector2(xCenter - y, yCenter + x));
		points.Add(new Vector2(xCenter + y, yCenter - x));
		points.Add(new Vector2(xCenter - y, yCenter - x));
	}

	protected new virtual void Dispose(bool disposing) // Fungsi Dispose() yang sebenarnya
	{
		if (disposing)
		{
			NodeUtils.DisposeAndNull(_primitif, "_primitif");
		}
	}
}
