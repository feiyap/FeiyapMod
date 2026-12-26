using System;
using UnityEngine;

[Serializable]
public class DictInfo : ScriptableObject
{
	[SerializeField]
	public string Title;

	[SerializeField]
	public DictDesc[] Desc;

	[SerializeField]
	public UnityEngine.Object MainImage;

	[SerializeField]
	public Dict_Type Type;

	[SerializeField]
	public Dict_Time Time;
}
