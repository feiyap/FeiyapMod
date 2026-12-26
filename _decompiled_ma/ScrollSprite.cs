using System;
using UnityEngine;

[Serializable]
public class ScrollSprite
{
	public string key;

	public Sprite sprite;

	public ScrollSprite(string K, Sprite sp)
	{
		key = K;
		sprite = sp;
	}
}
