using System.Collections;
using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadScript_StoryInit : MonoBehaviour
{
	public Text LoadText;

	public GameObject GardenMap;

	public GameObject MainCam;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log("리소스 로드 완료2");
		yield return new WaitForSeconds(1f);
		yield return SceneManager.LoadSceneAsync("Field", LoadSceneMode.Additive);
		MainCam.SetActive(value: false);
		LoadManager.Ins.ScreenFade.Fade = true;
		yield return new WaitForSeconds(2f);
		StartCoroutine(InitCo(LoadManager.Ins.NowSelectStoryPart));
	}

	private IEnumerator InitCo(string partName = "")
	{
		if (partName == "" || partName == "Intro")
		{
			PlayData.StoryPart = true;
			FieldSystem.instance.ClearMap();
			PlayData.NowStoryPart = NowSkipStoryPart.DISK0_0;
			AddressableLoadManager.LoadAsyncCompletion<GameObject>(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_MainStory1ActiveObejct).Gameobject_Path, AddressableLoadManager.ManageType.None).GetComponent<Dialogue>().Activate();
		}
		if (partName == "ControlCenter")
		{
			PlayData.StoryPart = true;
			FieldSystem.instance.ClearMap();
			PlayData.NowStoryPart = NowSkipStoryPart.DISK0_1;
			GameObject gameObject = Object.Instantiate(GardenMap, FieldSystem.instance.FieldMap.transform);
			if (gameObject.GetComponent<StageMapChange>() == null)
			{
				StageMapChange[] componentsInChildren = gameObject.GetComponentsInChildren<StageMapChange>(includeInactive: true);
				foreach (StageMapChange stageMapChange in componentsInChildren)
				{
					if (stageMapChange.MapName == "Garden")
					{
						MapChange.GoMapStatic(stageMapChange.PlayerArrivePositions[0]);
						break;
					}
				}
			}
			else
			{
				MapChange.GoMapStatic(gameObject.GetComponent<StageMapChange>().PlayerArrivePositions[0]);
			}
		}
		yield return new WaitForSeconds(1f);
		LoadManager.Ins.ScreenFade.Fade = false;
		SceneManager.UnloadSceneAsync("Load_StoryInit");
	}
}
