using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableVector3
{
	public float x;

	public float y;

	public float z;

	public SerializableVector3(Vector3 v3)
	{
		x = v3.x;
		y = v3.y;
		z = v3.z;
	}

	public Vector3 GetVector3()
	{
		return new Vector3(x, y, z);
	}
}
