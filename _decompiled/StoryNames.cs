using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StoryNames", menuName = "ChronoArk/이름목록")]
public class StoryNames : ScriptableObject
{
	[SerializeField]
	public List<string> Names;
}
