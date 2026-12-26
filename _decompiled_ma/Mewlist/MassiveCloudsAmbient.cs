using System;
using UnityEngine;

namespace Mewlist;

[Serializable]
public class MassiveCloudsAmbient
{
	[ColorUsage(false, true, 0f, 1000f, 0f, 200f)]
	[SerializeField]
	private Color skyColor = Color.blue;

	[ColorUsage(false, true, 0f, 1000f, 0f, 200f)]
	[SerializeField]
	private Color equatorColor = Color.cyan;

	[ColorUsage(false, true, 0f, 1000f, 0f, 200f)]
	[SerializeField]
	private Color groundColor = Color.gray;

	[SerializeField]
	private float luminanceFix;

	private readonly Color[] colors = new Color[3]
	{
		Color.blue,
		Color.cyan,
		Color.gray
	};

	public Color SkyColor
	{
		get
		{
			return Fix(skyColor);
		}
		set
		{
			skyColor = value;
		}
	}

	public Color EquatorColor
	{
		get
		{
			return Fix(equatorColor);
		}
		set
		{
			equatorColor = value;
		}
	}

	public Color GroundColor
	{
		get
		{
			return Fix(groundColor);
		}
		set
		{
			groundColor = value;
		}
	}

	private Color Fix(Color col)
	{
		float num = Mathf.Pow(2f, 0f - luminanceFix);
		return col / num;
	}

	public Color[] ToArray()
	{
		colors[0] = skyColor;
		colors[1] = equatorColor;
		colors[2] = groundColor;
		return colors;
	}
}
