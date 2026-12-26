using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StandingInfo
{
	public string Name;

	public float Height;

	[SerializeField]
	public List<string> SpriteNameList = new List<string>();
}
