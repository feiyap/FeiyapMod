using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

[Serializable]
public class RecordInfo : ScriptableObject
{
	[SerializeField]
	public string Title;

	[SerializeField]
	[TextArea]
	public string Desc;

	[SerializeField]
	public string Year;

	[SerializeField]
	public Sprite MainImage;

	[SerializeField]
	public Record_Character[] Characters;

	[SerializeField]
	public AssetReference RecordDialogue_add;

	[SerializeField]
	public Record_TimelinePos TimelinePos;

	[SerializeField]
	public int TimelinePercent;

	[SerializeField]
	public bool RecordEffect;
}
