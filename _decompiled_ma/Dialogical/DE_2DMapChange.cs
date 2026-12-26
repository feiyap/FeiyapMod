using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dialogical;

[Serializable]
public class DE_2DMapChange : DialogueEvent
{
	[SerializeField]
	public bool IsActiveMap;

	[SerializeField]
	public string ActiveMapString;

	[SerializeField]
	public GameObject Map;

	[SerializeField]
	public int ArrivePositionNum;

	[SerializeField]
	public bool ClearMap;

	public override string returnName()
	{
		if (IsActiveMap)
		{
			if (ActiveMapString != null)
			{
				return "2D 맵 전환 : " + ActiveMapString;
			}
			return "";
		}
		if (Map != null)
		{
			return "2D 맵 전환 : " + Map.name;
		}
		return "2D 맵 전환 : 경고! 맵이 없음";
	}

	public override IEnumerator EventOn()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(DialogueSceneMain.LastDialogueSceneName) && SceneManager.GetSceneByName(DialogueSceneMain.LastDialogueSceneName).isLoaded)
		{
			flag = true;
			yield return SceneManager.UnloadSceneAsync(DialogueSceneMain.LastDialogueSceneName);
		}
		foreach (GameObject item in FieldSystem.instance.OffOnBattle)
		{
			item.SetActive(value: true);
		}
		FieldSystem.instance.FieldMap.SetActive(value: true);
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("Field"));
		if (ClearMap)
		{
			FieldSystem.instance.ClearMap();
		}
		if (IsActiveMap)
		{
			StageMapChange[] componentsInChildren = FieldSystem.instance.FieldMap.GetComponentsInChildren<StageMapChange>(includeInactive: true);
			foreach (StageMapChange stageMapChange in componentsInChildren)
			{
				if (stageMapChange.MapName == ActiveMapString)
				{
					MapChange.GoMapStatic(stageMapChange.PlayerArrivePositions[ArrivePositionNum]);
					break;
				}
			}
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Map, FieldSystem.instance.FieldMap.transform);
			if (gameObject.GetComponent<StageMapChange>() == null)
			{
				StageMapChange[] componentsInChildren = gameObject.GetComponentsInChildren<StageMapChange>(includeInactive: true);
				foreach (StageMapChange stageMapChange2 in componentsInChildren)
				{
					if (stageMapChange2.MapName == ActiveMapString)
					{
						MapChange.GoMapStatic(stageMapChange2.PlayerArrivePositions[ArrivePositionNum]);
						break;
					}
				}
			}
			else
			{
				MapChange.GoMapStatic(gameObject.GetComponent<StageMapChange>().PlayerArrivePositions[ArrivePositionNum]);
			}
		}
		if (flag)
		{
			FieldSystem.instance.StartCoroutine(FieldSystem.instance.EffectDelaysCo());
		}
	}
}
