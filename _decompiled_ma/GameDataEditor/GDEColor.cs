using System;
using UnityEngine;

namespace GameDataEditor;

[Serializable]
public struct GDEColor(float pr, float pg, float pb, float pa)
{
	public float r = pr;

	public float g = pg;

	public float b = pb;

	public float a = pa;

	public static implicit operator GDEColor(Color pCol)
	{
		return new GDEColor(pCol.r, pCol.g, pCol.b, pCol.a);
	}

	public static implicit operator Color(GDEColor pCol)
	{
		return new Color(pCol.r, pCol.g, pCol.b, pCol.a);
	}
}
