using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StandingChangeInfo
{
	public string Name;

	public float Height;

	[SerializeField]
	public List<string> SpriteChangePath = new List<string>();

	public List<string> SpriteNameList = new List<string>();

	public EStandingChangeType StandingChangeType;
}
