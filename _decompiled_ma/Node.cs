using System;
using UnityEngine;

public class Node
{
	public Node Parent;

	public int F;

	public int G;

	public int H;

	public int MyCost;

	public Vector2 Pos;

	public void GHF(Vector2 Target)
	{
		H = (int)(10f * (Math.Abs(Pos.x - Target.x) + Math.Abs(Pos.y - Target.y)));
		if (Parent != null)
		{
			MyCost = 10;
			G = MyCost + Parent.G;
		}
		else
		{
			G = MyCost;
		}
		F = G + H;
	}

	public int Count()
	{
		int num = 0;
		Node node = this;
		while (node != null)
		{
			node = node.Parent;
			num++;
		}
		return num;
	}

	public Node FindAt(int Num)
	{
		Node node = this;
		while (node != null && --Num >= 0)
		{
			node = node.Parent;
		}
		return node;
	}
}
