using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableAlphaKeys
{
	public float[] alpha;

	public float[] time;

	public SerializableAlphaKeys(GradientAlphaKey[] gradAlphaKeys)
	{
		float[] array = new float[gradAlphaKeys.Length];
		float[] array2 = new float[gradAlphaKeys.Length];
		for (int i = 0; i < gradAlphaKeys.Length; i++)
		{
			array[i] = gradAlphaKeys[i].alpha;
			array2[i] = gradAlphaKeys[i].time;
		}
		alpha = array;
		time = array2;
	}

	public GradientAlphaKey[] GetAlphaKeys()
	{
		GradientAlphaKey[] array = new GradientAlphaKey[alpha.Length];
		for (int i = 0; i < alpha.Length; i++)
		{
			array[i].alpha = alpha[i];
			array[i].time = time[i];
		}
		return array;
	}
}
