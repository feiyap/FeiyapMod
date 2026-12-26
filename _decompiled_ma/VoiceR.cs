using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class VoiceR : MonoBehaviour
{
	public static bool VoiceRStarted;

	public static Dialogue NowStoryDial;

	private void Start()
	{
	}

	private void Update()
	{
		if (VoiceRStarted && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY)) && NowStoryDial != null)
		{
			NowStoryDial.DialogueEnd.Invoke();
		}
	}

	public IEnumerator _Voice(Dialogue dial)
	{
		MasterAudio.FadeBusToVolume("Ambi", 0f, 1f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		UIManager.inst.LetterBoxOn = true;
		yield return new WaitForSecondsRealtime(1f);
		dial.Activate();
		UIManager.inst.TextDialogue.NoSkip = false;
		yield return new WaitForSecondsRealtime(1f);
		VoiceRStarted = true;
	}

	public void Gl()
	{
		UIManager.inst.UIcameraAni.SetBool("VoiceGlitchOn", value: true);
	}

	public void GlEnd()
	{
		UIManager.inst.UIcameraAni.SetBool("VoiceGlitchOn", value: false);
	}

	public void AfterWorldSteamAchieveMent()
	{
		if (!PlayData.TSavedata.IsReplay && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[37]);
		}
	}
}
