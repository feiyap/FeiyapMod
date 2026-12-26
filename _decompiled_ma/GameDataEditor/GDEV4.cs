using System;
using UnityEngine;

namespace GameDataEditor;

[Serializable]
public struct GDEV4
{
	public float x;

	public float y;

	public float z;

	public float w;

	public GDEV4(float px, float py, float pz, float pw)
	{
		x = px;
		y = py;
		z = pz;
		w = pw;
	}

	public GDEV4(Vector4 pV4)
	{
		x = pV4.x;
		y = pV4.y;
		z = pV4.z;
		w = pV4.w;
	}

	public static implicit operator GDEV4(Vector4 pV4)
	{
		return new GDEV4(pV4.x, pV4.y, pV4.z, pV4.w);
	}

	public static implicit operator Vector4(GDEV4 pV4)
	{
		return new Vector4(pV4.x, pV4.y, pV4.z, pV4.w);
	}
}
