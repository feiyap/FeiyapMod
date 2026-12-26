using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerJump : MonoBehaviour
{
	private Vector2 jumpvector = new Vector2(0f, 300f);

	public float JumpSpeed;

	[HideInInspector]
	public float Jump = 0.042f;

	[HideInInspector]
	public float grav = 0.0032f;

	public int JumpLeft;

	public int AchieveforJump;

	public bool JumpVer;

	public PlayerController MainCont;

	private void Start()
	{
		Jump = 0.043f;
		grav = 0.0033f;
	}

	public void FixedUpdate()
	{
		if (JumpSpeed != 0f)
		{
			MainCont.LucyCharMiantr.Translate(0f, JumpSpeed, 0f);
			JumpSpeed -= grav;
		}
		if (MainCont.LucyCharMiantr.localPosition.y <= 0f)
		{
			MainCont.LucyCharMiantr.localPosition = Vector2.zero;
			JumpSpeed = 0f;
		}
		if (!(JumpSpeed <= 0f) || !(MainCont.LucyCharMiantr.localPosition.y <= 0.07f))
		{
			return;
		}
		JumpLeft = 1;
		AchieveforJump = 1;
		if (PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == "Scroll_Quick_Buff") != null)
		{
			JumpLeft += PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == "Scroll_Quick_Buff").StackNum;
			AchieveforJump += PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == "Scroll_Quick_Buff").StackNum;
		}
		if (PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == GDEItemKeys.Buff_B_Scroll_Vitality) != null)
		{
			JumpLeft += PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == GDEItemKeys.Buff_B_Scroll_Vitality).StackNum;
			AchieveforJump += PlayData.TSavedata.LucyInfo.Buffs_Field.Find((Buff a) => a.BuffData.Key == GDEItemKeys.Buff_B_Scroll_Vitality).StackNum;
		}
	}

	private void Update()
	{
		if (!MainCont.enabled)
		{
			return;
		}
		if (Input.GetMouseButton(0) && Input.GetMouseButtonDown(1) && !MainCont.StopRun && !EventSystem.current.IsPointerOverGameObject() && JumpLeft >= 1)
		{
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[0]);
				if (AchieveforJump >= 4 && JumpLeft == 1)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[1]);
				}
			}
			MasterAudio.PlaySound("Jump");
			JumpLeft--;
			JumpSpeed = Jump;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.Space) && !MainCont.StopRun && JumpLeft >= 1)
			{
				if (SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[0]);
					if (AchieveforJump >= 4 && JumpLeft == 1)
					{
						SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[1]);
					}
				}
				MasterAudio.PlaySound("Jump");
				JumpLeft--;
				JumpSpeed = Jump;
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]) && !MainCont.StopRun && JumpLeft >= 1)
		{
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[0]);
				if (AchieveforJump >= 4 && JumpLeft == 1)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[1]);
				}
			}
			MasterAudio.PlaySound("Jump");
			JumpLeft--;
			JumpSpeed = Jump;
		}
		if (GamepadManager.IsLayoutMode || !GamepadManager.PadOn || !Input.GetKeyDown(GamepadManager.XBOX_B_KEY) || MainCont.StopRun || JumpLeft < 1)
		{
			return;
		}
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[0]);
			if (AchieveforJump >= 4 && JumpLeft == 1)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[1]);
			}
		}
		MasterAudio.PlaySound("Jump");
		JumpLeft--;
		JumpSpeed = Jump;
	}
}
