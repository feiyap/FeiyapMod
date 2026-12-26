using DarkTonic.MasterAudio;
using UnityEngine;

public class MasterMap_ChangeBGM : MonoBehaviour
{
	private bool changeBGM;

	private void Start()
	{
		changeBGM = SaveManager.NowData.GameOptions.ChangeLastBossBGM;
	}

	private void Update()
	{
		if (changeBGM == SaveManager.NowData.GameOptions.ChangeLastBossBGM)
		{
			return;
		}
		changeBGM = SaveManager.NowData.GameOptions.ChangeLastBossBGM;
		if (changeBGM)
		{
			MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(Intro)");
			MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase1_(loop)");
			MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Intro)");
			MasterAudio.StopAllOfSound("Azar_Boss_Theme_Phase2_(Loop)");
			MasterAudio.PlaySound("Challenge_Loop");
		}
		else
		{
			MasterAudio.StopAllOfSound("Challenge_Loop");
			if (!BattleEvent_LBFirst.MainP.CutDownDialogue)
			{
				MasterAudio.PlaySound("Azar_Boss_Theme_Phase1_(Intro)");
			}
			else
			{
				MasterAudio.PlaySound("Azar_Boss_Theme_Phase2_(Intro)");
			}
		}
	}
}
