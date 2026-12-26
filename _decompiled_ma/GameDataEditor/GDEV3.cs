using System;
using UnityEngine;

namespace GameDataEditor;

[Serializable]
public struct GDEV3
{
	public float x;

	public float y;

	public float z;

	public GDEV3(float px, float py, float pz)
	{
		x = px;
		y = py;
		z = pz;
	}

	public GDEV3(Vector3 pV3)
	{
		x = pV3.x;
		y = pV3.y;
		z = pV3.z;
	}

	public static implicit operator GDEV3(Vector3 pV3)
	{
		return new GDEV3(pV3.x, pV3.y, pV3.z);
	}

	public static implicit operator Vector3(GDEV3 pV3)
	{
		return new Vector3(pV3.x, pV3.y, pV3.z);
	}
}
