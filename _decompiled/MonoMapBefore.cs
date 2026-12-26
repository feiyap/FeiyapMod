using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class MonoMapBefore : MonoBehaviour
{
	public GameObject StartLucyCutScene;

	private IEnumerator Start()
	{
		MasterAudio.PlaySound("Intro_Noise");
		GameObject cutSceneObj = UIManager.InstantiateActive(StartLucyCutScene);
		PlayData.TSavedata.CanOpenCharStat = false;
		UIManager.FieldUIOff();
		FieldSystem.instance.Playercontrol.ToGray();
		UIManager.inst.ForceFadeIn();
		FieldSystem.instance.Player.SetActive(value: true);
		yield return new WaitForSecondsRealtime(1f);
		UIManager.FieldUIOff();
		FieldSystem.instance.Playercontrol.ToGray();
		UIManager.inst.ForceFadeIn();
		FieldSystem.instance.Player.SetActive(value: true);
		UIManager.inst.CallSkipNotice(cutSceneObj, 1f);
	}

	private void Update()
	{
	}

	public void MoveNext()
	{
		UIManager.inst.StartCoroutine(NextMap());
	}

	public IEnumerator NextMap()
	{
		yield return UIManager.inst.FadeBlack_Out();
		FieldSystem.instance.GoTrueend_ClockTower();
		PlayData.TSavedata.CanOpenCharStat = true;
		MasterAudio.StopAllOfSound("Intro_Ambi");
	}
}
