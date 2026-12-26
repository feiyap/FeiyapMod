using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dialogical;

[Serializable]
public class DE_3DMapChange : DialogueEvent
{
	[SerializeField]
	public GameObject Map;

	public override string returnName()
	{
		if (Map != null)
		{
			return "3D 맵 전환 : " + Map.name;
		}
		return "3D 맵 전환 : 경고! 맵이 없음";
	}

	public override IEnumerator EventOn()
	{
		if (SceneManager.GetSceneByName("DialogueScene").isLoaded)
		{
			yield return SceneManager.UnloadSceneAsync("DialogueScene");
		}
		foreach (GameObject item in FieldSystem.instance.OffOnBattle)
		{
			item.SetActive(value: false);
		}
		FieldSystem.instance.FieldMap.SetActive(value: false);
		yield return SceneManager.LoadSceneAsync("DialogueScene", LoadSceneMode.Additive);
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("DialogueScene"));
	}
}
