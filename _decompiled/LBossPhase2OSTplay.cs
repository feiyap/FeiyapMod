using DarkTonic.MasterAudio;
using UnityEngine;

public class LBossPhase2OSTplay : MonoBehaviour
{
	private void Start()
	{
		if (!SaveManager.NowData.GameOptions.ChangeLastBossBGM)
		{
			MasterAudio.PlaySound("Azar_Boss_Theme_Phase2_(Intro)");
		}
	}
}
