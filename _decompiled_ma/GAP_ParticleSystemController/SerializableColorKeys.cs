using System;
using UnityEngine;

namespace GAP_ParticleSystemController;

[Serializable]
public class SerializableColorKeys
{
	public SerializableColor[] color;

	public float[] time;

	public SerializableColorKeys(GradientColorKey[] gradColorKeys)
	{
		SerializableColor[] array = new SerializableColor[gradColorKeys.Length];
		float[] array2 = new float[gradColorKeys.Length];
		for (int i = 0; i < gradColorKeys.Length; i++)
		{
			array[i] = new SerializableColor(gradColorKeys[i].color);
			array2[i] = gradColorKeys[i].time;
		}
		color = array;
		time = array2;
	}

	public GradientColorKey[] GetColorKeys()
	{
		GradientColorKey[] array = new GradientColorKey[color.Length];
		for (int i = 0; i < color.Length; i++)
		{
			array[i].color = color[i].GetColor();
			array[i].time = time[i];
		}
		return array;
	}
}
