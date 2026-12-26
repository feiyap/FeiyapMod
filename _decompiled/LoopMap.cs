using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using UnityEngine.Video;

public class LoopMap : MonoBehaviour
{
	public GameObject TimeObject;

	public VideoPlayer SkipScene;

	public RawImage SkipRender;

	public Animator LoopUI;

	public Transform Objects;

	public GameObject LoopNumberLongScene;

	public GameObject SecondDeath;

	public AssetReference MainStory5LucyWakeUpObj;

	public GameObject CameraObj;

	public GameObject CanvasObj;

	private bool IsSkip;

	private float Timer;

	private void Start()
	{
		for (int i = 0; i < 30; i++)
		{
			GameObject obj = Object.Instantiate(TimeObject, new Vector3(0f, 0f, -20 + -30 * i), Quaternion.identity, Objects);
			obj.transform.GetChild(0).GetComponent<Animator>().speed = Misc.NumToPer(30f, i) / 100f;
			SpriteRenderer[] componentsInChildren = obj.GetComponentsInChildren<SpriteRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].sortingOrder = i;
			}
		}
		if (!PlayData.TSavedata.IsReplay)
		{
			StartCoroutine(EndDelete());
		}
	}

	private void Update()
	{
		if (IsSkip)
		{
			return;
		}
		if (SaveManager.NowData.CheckLoopMap && (Input.anyKeyDown || GamepadManager.IsPadKeyDown))
		{
			IsSkip = true;
			MasterAudio.StopAllOfSound("Reset");
		}
		if (!IsSkip)
		{
			Timer += Time.deltaTime;
			if (Timer >= 6.3f)
			{
				IsSkip = true;
			}
		}
	}

	private IEnumerator EndDelete()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress == 6)
		{
			UIManager.FieldUIOff();
		}
		yield return new WaitUntil(() => IsSkip);
		if (SaveManager.NowData.TryNum >= 2 && SaveManager.NowData.TutorialEnd && !SaveManager.NowData.ViewLoop && SaveManager.NowData.storydata.MainStoryProgress < 2)
		{
			LoopUI.transform.GetComponent<LoopScript>().IgnorPause = false;
			LoopUI.gameObject.SetActive(value: false);
			SecondDeath.SetActive(value: true);
			Objects.gameObject.SetActive(value: false);
			CameraObj.GetComponent<Animator>().enabled = false;
			CameraObj.GetComponent<LoopCamera>().Fog = Color.black;
			CanvasObj.SetActive(value: false);
			yield break;
		}
		LoopUI.SetBool("End", value: true);
		bool flag = true;
		if (LoopUI.gameObject.GetComponent<LoopScript>().StoryLoop2 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			if (SaveManager.NowData.storydata.MainStoryProgress == 3)
			{
				SaveManager.NowData.storydata.MainStoryProgress = 4;
				LoopUI.SetBool("LoopSpacial", value: true);
				Object.Destroy(LoopUI.gameObject);
				flag = false;
				UIManager.InstantiateActive(LoopNumberLongScene).GetComponentInChildren<LoopNumberScene>().Init1();
			}
			else if (SaveManager.NowData.storydata.MainStoryProgress == 6)
			{
				SaveManager.NowData.storydata.MainStoryProgress = 7;
				LoopUI.SetBool("LoopSpacial", value: true);
				Object.Destroy(LoopUI.gameObject);
				flag = false;
				UIManager.InstantiateActive(LoopNumberLongScene).GetComponentInChildren<LoopNumberScene>().Init2();
			}
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 8 && !SaveManager.NowData.storydata.LucyWakeUp)
		{
			SaveManager.savemanager.Save();
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
			AddressableLoadManager.Instantiate(MainStory5LucyWakeUpObj, AddressableLoadManager.ManageType.Stage);
		}
		else if (flag)
		{
			FieldSystem.instance.LucyRoomInit();
		}
		SaveManager.NowData.CheckLoopMap = true;
		Object.Destroy(base.transform.parent.gameObject);
	}
}
