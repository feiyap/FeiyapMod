using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dialogical;

[Serializable]
public class DE_3DMapChangeScene : DialogueEvent
{
	[SerializeField]
	public string MapString;

	public override string returnName()
	{
		if (!string.IsNullOrEmpty(MapString))
		{
			return "3D 맵 전환 (씬) : " + MapString;
		}
		return "3D 맵 전환 (씬) : 경고! 맵이 없음";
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
		yield return SceneManager.LoadSceneAsync(MapString, LoadSceneMode.Additive);
		SceneManager.SetActiveScene(SceneManager.GetSceneByName(MapString));
		DialogueSceneMain component = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load("DialogueSystemPrefap"))).GetComponent<DialogueSceneMain>();
		DialogueSceneMain.LastDialogueSceneName = MapString;
		component.MainMap = DialogueMap.MainMap;
		component.MainMap.transform.SetParent(component.MainMapTrans);
		component.MainMap.MainSystemLoad();
		component.Init();
	}
}
