namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public enum LineStyle
{
	Solid,
	Dotted,
	Dashed,
	DashDot
}

public partial class Primitif: RefCounted
{
	public List<Vector2> LineDDA(float xa, float ya, float xb, float yb)
	{
		float dx = xb - xa;
		float dy = yb - ya;
		float steps;
		float xIncrement;
		float yIncrement;
		float x = xa;
		float y = ya;

		List<Vector2> res = new List<Vector2>();

		if (Mathf.Abs(dx) > Mathf.Abs(dy))
		{
			steps = Mathf.Abs(dx);
		}
		else
		{
			steps = Mathf.Abs(dy);
		}

		xIncrement = dx / steps;
		yIncrement = dy / steps;

		res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y)));

		for (int k = 0; k < steps; k++)
		{
			x += xIncrement;
			y += yIncrement;
			res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y))); 
		}

		return res;
	}

	public List<Vector2> LineBresenham(float xa, float ya, float xb, float yb)
	{
		List<Vector2> res = new List<Vector2>();
		int x1 = (int)xa;
		int y1 = (int)ya;
		int x2 = (int)xb;
		int y2 = (int)yb;

		int dx = Math.Abs(x2 - x1);
		int dy = Math.Abs(y2 - y1);
		int sx = (x1 < x2) ? 1 : -1;
		int sy = (y1 < y2) ? 1 : -1;
		int err = dx - dy;

		while (true)
		{
			res.Add(new Vector2(x1, y1));
			if (x1 == x2 && y1 == y2) break;
			int e2 = 2 * err;
			if (e2 > -dy) { err -= dy; x1 += sx; }
			if (e2 < dx) { err += dx; y1 += sy; }
		}
		return res;
	}

	public List<Vector2> Margin()
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginTop));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginBottom, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginLeft, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginRight, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		return res;
	}

	public List<Vector2> Persegi(float x, float y, float ukuran)
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(x, y, x + ukuran, y));
		res.AddRange(LineBresenham(x + ukuran, y + 1, x + ukuran, y + ukuran)); 
		res.AddRange(LineBresenham(x + ukuran - 1, y + ukuran, x, y + ukuran)); 
		res.AddRange(LineBresenham(x, y + ukuran - 1, x, y + 1)); 
		return res;
	}

	public List<Vector2> PersegiPanjang(float x, float y, float panjang, float lebar)
	{
		List<Vector2> res = new List<Vector2>();
		return res;
	}

	public List<Vector2> SegitigaSiku(Vector2 titikAwal, int alas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		Vector2 A = titikAwal;
		Vector2 B = new Vector2(A.X + alas, A.Y);
		Vector2 C = new Vector2(A.X, A.Y - tinggi);

		res.AddRange(LineBresenham(A.X, A.Y, B.X, B.Y));
		res.AddRange(LineBresenham(B.X, B.Y, C.X, C.Y));
		res.AddRange(LineBresenham(C.X, C.Y, A.X, A.Y));

		return res;
	}
	
	public List<Vector2> SegitigaSamaKaki(Vector2 titikAwal, int alas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		// Titik A = kiri alas
		Vector2 A = titikAwal;

		// Titik B = kanan alas
		Vector2 B = new Vector2(A.X + alas, A.Y);

		// Titik C = puncak, berada di tengah alas, naik setinggi "tinggi"
		Vector2 C = new Vector2(A.X + alas / 2, A.Y - tinggi);

		// Gambar sisi-sisi dengan Bresenham
		res.AddRange(LineBresenham(A.X, A.Y, B.X, B.Y)); // alas
		res.AddRange(LineBresenham(B.X, B.Y, C.X, C.Y)); // sisi miring kanan
		res.AddRange(LineBresenham(C.X, C.Y, A.X, A.Y)); // sisi miring kiri

		return res;
	}

	
	public List<Vector2> GarisLineDDA(float xa, float ya, float xb, float yb)
	{
		List<Vector2> res = new List<Vector2>();
		float dx = xb - xa;
		float dy = yb - ya;
		float steps = Math.Max(Mathf.Abs(dx), Mathf.Abs(dy));
		float xInc = dx / steps;
		float yInc = dy / steps;

		float x = xa;
		float y = ya;
		
		for (int i = 0; i <= steps; i++)
		{
			res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y)));
			x += xInc;
			y += yInc;
		}
		return res;
	}

	public List<Vector2> TrapesiumSiku(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		Vector2 A = titikAwal;
		Vector2 B = new Vector2(A.X + panjangAtas, A.Y);
		Vector2 C = new Vector2(A.X + panjangBawah, A.Y - tinggi);
		Vector2 D = new Vector2(A.X, A.Y - tinggi);

		res.AddRange(LineBresenham(A.X, A.Y, B.X, B.Y));
		res.AddRange(LineBresenham(B.X, B.Y, C.X, C.Y));
		res.AddRange(LineBresenham(C.X, C.Y, D.X, D.Y));
		res.AddRange(LineBresenham(D.X, D.Y, A.X, A.Y));

		return res;
	}

	public List<Vector2> TrapesiumSamaKaki(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		Vector2 A = titikAwal;
		Vector2 B = new Vector2(A.X + panjangBawah, A.Y);
		int offset = (panjangBawah - panjangAtas) / 2;
		Vector2 C = new Vector2(A.X + panjangBawah - offset, A.Y - tinggi);
		Vector2 D = new Vector2(A.X + offset, A.Y - tinggi);

		res.AddRange(LineBresenham(A.X, A.Y, B.X, B.Y));
		res.AddRange(LineBresenham(B.X, B.Y, C.X, C.Y));
		res.AddRange(LineBresenham(C.X, C.Y, D.X, D.Y));
		res.AddRange(LineBresenham(D.X, D.Y, A.X, A.Y));

		return res;
	}

	public List<Vector2> Trapesium(Vector2 titikAwal, float alasAtas, float alasBawah, float tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		Vector2 A = titikAwal;
		Vector2 B = new Vector2(A.X + alasBawah, A.Y);
		Vector2 C = new Vector2(A.X + (alasBawah - alasAtas) / 2 + alasAtas, A.Y - tinggi);
		Vector2 D = new Vector2(A.X + (alasBawah - alasAtas) / 2, A.Y - tinggi);

		res.AddRange(GarisLineDDA(A.X, A.Y, B.X, B.Y));
		res.AddRange(GarisLineDDA(B.X, B.Y, C.X, C.Y));
		res.AddRange(GarisLineDDA(C.X, C.Y, D.X, D.Y));
		res.AddRange(GarisLineDDA(D.X, D.Y, A.X, A.Y));

		return res;
	}

	public List<Vector2> JajarGenjang(Vector2 titikAwal, float alas, float tinggi, float miring)
	{
		List<Vector2> res = new List<Vector2>();
		Vector2 A = titikAwal;
		Vector2 B = new Vector2(A.X + alas, A.Y);
		Vector2 C = new Vector2(B.X + miring, B.Y - tinggi);
		Vector2 D = new Vector2(A.X + miring, A.Y - tinggi);

		res.AddRange(GarisLineDDA(A.X, A.Y, B.X, B.Y));
		res.AddRange(GarisLineDDA(B.X, B.Y, C.X, C.Y));
		res.AddRange(GarisLineDDA(C.X, C.Y, D.X, D.Y));
		res.AddRange(GarisLineDDA(D.X, D.Y, A.X, A.Y));

		return res;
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

	private void CirclePlotPoints(int xc, int yc, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(xc + x, yc + y));
		points.Add(new Vector2(xc - x, yc + y));
		points.Add(new Vector2(xc + x, yc - y));
		points.Add(new Vector2(xc - x, yc - y));
		points.Add(new Vector2(xc + y, yc + x));
		points.Add(new Vector2(xc - y, yc + x));
		points.Add(new Vector2(xc + y, yc - x));
		points.Add(new Vector2(xc - y, yc - x));
	}


	

	public List<Vector2> EllipseMidpoint(int xCenter, int yCenter, int rx, int ry)
	{
		List<Vector2> points = new List<Vector2>();

		int x = 0;
		int y = ry;

		float rxSq = rx * rx;
		float rySq = ry * ry;

		float dx = 2 * rySq * x;
		float dy = 2 * rxSq * y;

		EllipsePlotPoints(xCenter, yCenter, x, y, points);

		// Region 1
		float d1 = rySq - (rxSq * ry) + (0.25f * rxSq);
		while (dx < dy)
		{
			x++;
			dx += 2 * rySq;

			if (d1 < 0)
			{
				d1 += rySq + dx;
			}
			else
			{
				y--;
				dy -= 2 * rxSq;
				d1 += rySq + dx - dy;
			}
			EllipsePlotPoints(xCenter, yCenter, x, y, points);
		}

		// Region 2
		float d2 = (rySq) * ((x + 0.5f) * (x + 0.5f)) + (rxSq) * ((y - 1) * (y - 1)) - (rxSq * rySq);
		while (y > 0)
		{
			y--;
			dy -= 2 * rxSq;

			if (d2 > 0)
			{
				d2 += rxSq - dy;
			}
			else
			{
				x++;
				dx += 2 * rySq;
				d2 += rxSq - dy + dx;
			}
			EllipsePlotPoints(xCenter, yCenter, x, y, points);
		}

		return points;
	}

	private void EllipsePlotPoints(int xCenter, int yCenter, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(xCenter + x, yCenter + y));
		points.Add(new Vector2(xCenter - x, yCenter + y));
		points.Add(new Vector2(xCenter + x, yCenter - y));
		points.Add(new Vector2(xCenter - x, yCenter - y));
	}
	
	public List<Vector2> SegiEnam(Vector2 center, float size)
	{
		List<Vector2> res = new List<Vector2>();

		for (int i = 0; i < 6; i++)
		{
			float angle1 = Mathf.DegToRad(60 * i);
			float angle2 = Mathf.DegToRad(60 * ((i + 1) % 6));

			Vector2 p1 = new Vector2(center.X + size * Mathf.Cos(angle1), center.Y + size * Mathf.Sin(angle1));
			Vector2 p2 = new Vector2(center.X + size * Mathf.Cos(angle2), center.Y + size * Mathf.Sin(angle2));

			res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));
		}

		return res;
	}
	
	public List<Vector2> ApplyLineStyle(List<Vector2> original, LineStyle style)
	{
		List<Vector2> styled = new List<Vector2>();

		int counter = 0;
		foreach (var point in original)
		{
			switch (style)
			{
				case LineStyle.Solid:
					styled.Add(point);
					break;

				case LineStyle.Dotted:
					if (counter % 5 == 0) // tiap 5 pixel ambil 1
						styled.Add(point);
					break;

				case LineStyle.Dashed:
					if ((counter / 10) % 2 == 0) // 10 pixel on, 10 pixel off
						styled.Add(point);
					break;

				case LineStyle.DashDot:
					if ((counter / 15) % 3 == 0) // 15 pixel garis
						styled.Add(point);
					else if ((counter % 15) == 0) 
						styled.Add(point);
					break;
			}
			counter++;
		}

		return styled;
	}
	
	public List<Vector2> BelahKetupat(Vector2 center, float width, float height)
	{
		List<Vector2> points = new List<Vector2>();


		points.Add(new Vector2(center.X, center.Y - height / 2)); // atas
		points.Add(new Vector2(center.X + width / 2, center.Y));  // kanan
		points.Add(new Vector2(center.X, center.Y + height / 2)); // bawah
		points.Add(new Vector2(center.X - width / 2, center.Y));  // kiri


		points.Add(points[0]);

		return points;
	}

	
	
	

} 
