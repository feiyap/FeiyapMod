using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class Dochichi : MonoBehaviour
{
	public AssetReference AchaiveMap;

	public Dialogue FirstTalk;

	public Dialogue AgainTalk;

	private void Start()
	{
		if (SaveManager.NowData.Quest_Dorchi < 4 || SaveManager.NowData.storydata.MainStoryProgress < 8 || PlayData.TSavedata.StageNum != 3 || !PlayData.SpalcialRule.IsEmpty())
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
	}

	public void Goacra()
	{
		GoAchaive(Fast: true);
	}

	public static void GoAchaive(bool Fast)
	{
		if (Fast)
		{
			SaveManager.NowData.TimeMoney -= 2;
		}
		FieldSystem.DelayInput(Goachive());
	}

	public static IEnumerator Goachive()
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		MasterAudio.StopAllOfSound("Campfire");
		FieldSystem.instance.ClearMap();
		yield return new WaitForSecondsRealtime(2f);
		AddressableLoadManager.Instantiate("Assets/GDEDatas/FieldObject/Shard/Root(FinalStory).prefab", AddressableLoadManager.ManageType.Character, FieldSystem.instance.FieldMap.transform).GetComponent<MapChange>().GoMap();
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
	}

	public static void GoFastAchiveSaveLoad()
	{
		FieldSystem.instance.ClearMap();
		AddressableLoadManager.Instantiate("Assets/GDEDatas/FieldObject/Shard/Root(FinalStory).prefab", AddressableLoadManager.ManageType.Character, FieldSystem.instance.FieldMap.transform).GetComponent<MapChange>().GoMap();
	}

	public void TalkTalk()
	{
		if (!SaveManager.NowData.storydata.DochichiTalk)
		{
			FirstTalk.Activate();
			SaveManager.NowData.storydata.DochichiTalk = true;
		}
		else
		{
			AgainTalk.Activate();
		}
	}
}
