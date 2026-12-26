using System;
using UnityEngine;

namespace GameDataEditor;

[Serializable]
public struct GDEV2(float px, float py)
{
	public float x = px;

	public float y = py;

	public static implicit operator GDEV2(Vector2 pV2)
	{
		return new GDEV2(pV2.x, pV2.y);
	}

	public static implicit operator Vector2(GDEV2 pV2)
	{
		return new Vector2(pV2.x, pV2.y);
	}
}
