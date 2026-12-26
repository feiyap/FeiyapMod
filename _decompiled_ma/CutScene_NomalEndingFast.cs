using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CutScene_NomalEndingFast : MonoBehaviour
{
	private void Start()
	{
		MasterAudio.FadeBusToVolume("BGM", 1f, 0f);
		if (!PlayData.TSavedata.IsReplay)
		{
			if (PlayData.TSavedata.SavedNowItems.Count != 0)
			{
				SaveManager.NowData.SavedPreviousItems.Clear();
				SaveManager.NowData.SavedPreviousItems.AddRange(PlayData.TSavedata.SavedNowItems);
				PlayData.TSavedata.SavedNowItems.Clear();
			}
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[35]);
			}
		}
		GetComponent<MovingCutScene>().StartCut(0.5f);
	}

	private void Update()
	{
		if (Input.anyKey)
		{
			Time.timeScale = 15f;
		}
		else
		{
			Time.timeScale = 1f;
		}
		if (!(base.transform.parent.gameObject == UIManager.inst.FadeUp))
		{
			base.transform.SetParent(UIManager.inst.FadeUp.transform);
			base.transform.localPosition = Vector3.zero;
		}
	}

	public void CraditEnd()
	{
		UIManager.inst.StartCoroutine(_CraditEnd());
		Time.timeScale = 1f;
		Object.Destroy(base.gameObject);
		Time.timeScale = 1f;
	}

	public IEnumerator _CraditEnd()
	{
		Time.timeScale = 1f;
		MasterAudio.StopEverything();
		if (!PlayData.TSavedata.IsReplay)
		{
			if (SaveManager.NowData.storydata.MainStoryProgress == 8)
			{
				SaveManager.NowData.storydata.MainStoryProgress = 9;
			}
			GameObject obj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ResultUI, AddressableLoadManager.ManageType.EachStage);
			obj.transform.SetParent(UIManager.inst.FadeUp.transform);
			obj.GetComponent<ResultUI>().FadeUp = true;
			obj.GetComponent<ResultUI>().Etype = EEndingType.Normal;
			Time.timeScale = 1f;
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			Time.timeScale = 1f;
			yield return new WaitUntil(() => PlayData.TSavedata.IsResult);
			SaveManager.NowData.statistics.NormalEndingClear = true;
			SaveManager.savemanager.Save();
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
			FieldSystem.GoLucyStartRoom();
		}
		else
		{
			FieldSystem.instance.ClearMap();
			UIManager.DestroyAllUI();
			FieldSystem.instance.ReturnToReplayUI();
		}
		PlayData.IsSkip = false;
	}
}
