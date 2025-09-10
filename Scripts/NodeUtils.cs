namespace Godot;

using Godot;
using System.Collections.Generic;

public static class NodeUtils
{
	public static void DisposeAndNull(RefCounted obj, string objName)
	{
		GD.Print($"{objName} is null: {obj == null}");
		obj?.Dispose();
		obj = null;
		GD.Print($"{objName} is null after dispose and null: {obj == null}");
	}

	public static List<Vector2> CheckPrimitif(Primitif primitif)
	{
		if (primitif == null)
		{
			GD.PrintErr("Node Primitif belum di-assign!");
			return new List<Vector2>();
		}
		return null; // Indicate that primitif is not null
	}
	
		//public List<Vector2> SegiEnam(Vector2 center, float size)
	//{
		//List<Vector2> res = new List<Vector2>();
//
		//for (int i = 0; i < 6; i++)
		//{
			//float angle1 = Mathf.DegToRad(60 * i);
			//float angle2 = Mathf.DegToRad(60 * ((i + 1) % 6));
//
			//Vector2 p1 = new Vector2(center.X + size * Mathf.Cos(angle1), center.Y + size * Mathf.Sin(angle1));
			//Vector2 p2 = new Vector2(center.X + size * Mathf.Cos(angle2), center.Y + size * Mathf.Sin(angle2));
//
			//res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));
		//}
	//}
}
