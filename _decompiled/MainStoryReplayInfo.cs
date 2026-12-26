using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

[Serializable]
[CreateAssetMenu(fileName = "MainStroyReplay", menuName = "ChronoArk/MainStroyReplay")]
public class MainStoryReplayInfo : ScriptableObject
{
	[SerializeField]
	public string Title;

	[SerializeField]
	[TextArea]
	public string Desc;

	public AssetReference MainImage;

	public EStoryPartType StoryPartType;

	public int Index;
}
