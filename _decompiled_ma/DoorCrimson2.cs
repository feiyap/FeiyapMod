using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class DoorCrimson2 : MonoBehaviour
{
	public Transform StoryTf;

	public Transform LucyPos;

	public GameObject ArchiveColObj;

	public GameObject Arrow;

	public AssetReference RootMap_REF;

	[HideInInspector]
	public GameObject RootMap;

	public MapChange MainMapchange;

	private string prevLucySkin;

	private void Start()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress == 6 || PlayData.TSavedata.IsReplay)
		{
			prevLucySkin = SaveManager.NowData.LucySkin;
			CharacterSkinData.ChangeSkin("skin_1");
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo)
			{
				AddressableLoadManager.Instantiate("Assets/Map/LucyStory4/LucyStory4.prefab", AddressableLoadManager.ManageType.Stage, new Vector3(16f, 13.5f, 0f), Quaternion.identity, FieldSystem.instance.FieldMap.transform).GetComponent<Story4Script>().Story_4_1Map.TargetPos = LucyPos;
			}
			else if (PlayData.TSavedata.IsReplay)
			{
				AddressableLoadManager.Instantiate("Assets/Map/LucyStory4/LucyStory4.prefab", AddressableLoadManager.ManageType.Stage, new Vector3(16f, 13.5f, 0f), Quaternion.identity, FieldSystem.instance.FieldMap.transform).GetComponent<Story4Script>().Story_4_1Map.TargetPos = LucyPos;
			}
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8 && !PlayData.TSavedata.IsReplay && PlayData.TSavedata.StageNum == 3)
		{
			Arrow.SetActive(value: true);
			ArchiveColObj.SetActive(value: true);
		}
		else
		{
			Arrow.SetActive(value: false);
			ArchiveColObj.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (base.transform.parent.GetComponent<StageMapChange>() == null)
		{
			base.transform.SetParent(StageSystem.instance.StageMapObject.transform);
		}
	}

	public void Collision()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8 || PlayData.TSavedata.SpRule == null || !(PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo))
		{
			MasterAudio.FadeOutAllOfSound("RW_field", 1f);
			if (RootMap == null)
			{
				RootMap = AddressableLoadManager.Instantiate(RootMap_REF, AddressableLoadManager.ManageType.Stage, FieldSystem.instance.FieldMap.transform);
				RootMap.GetComponent<MapChange>().GoMapBlack();
				RootMap.GetComponent<RootStoryScript>().RedWildernessmap = MainMapchange;
			}
			else
			{
				RootMap.GetComponent<MapChange>().GoMapBlack();
			}
		}
	}

	private void OnDestroy()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress == 6 || PlayData.TSavedata.IsReplay)
		{
			CharacterSkinData.ChangeSkin(prevLucySkin);
		}
	}
}
