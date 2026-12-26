using Steamworks;
using UnityEngine;

internal class SteamStatsAndAchievements : MonoBehaviour
{
	public enum Achievement
	{
		ACHIEVEMENT_LUCY2,
		NEW_ACHIEVEMENT_1_3,
		NEW_ACHIEVEMENT_1_4,
		NEW_ACHIEVEMENT_1_5,
		NEW_ACHIEVEMENT_1_6,
		NEW_ACHIEVEMENT_1_7,
		NEW_ACHIEVEMENT_1_8,
		NEW_ACHIEVEMENT_1_9,
		NEW_ACHIEVEMENT_1_10,
		NEW_ACHIEVEMENT_1_11,
		NEW_ACHIEVEMENT_1_12,
		NEW_ACHIEVEMENT_1_13,
		NEW_ACHIEVEMENT_1_14,
		NEW_ACHIEVEMENT_1_15,
		NEW_ACHIEVEMENT_1_16,
		NEW_ACHIEVEMENT_1_17,
		NEW_ACHIEVEMENT_1_18,
		NEW_ACHIEVEMENT_1_19,
		NEW_ACHIEVEMENT_1_20,
		NEW_ACHIEVEMENT_1_22,
		NEW_ACHIEVEMENT_1_23,
		NEW_ACHIEVEMENT_1_24,
		NEW_ACHIEVEMENT_1_25,
		NEW_ACHIEVEMENT_1_26,
		NEW_ACHIEVEMENT_1_27,
		NEW_ACHIEVEMENT_1_28,
		BloodMist_1,
		BloodMist_2,
		BloodMist_3,
		BloodMist_4,
		BloodMist_5,
		NEW_ACHIEVEMENT_1_29,
		NEW_ACHIEVEMENT_4_4,
		NEW_ACHIEVEMENT_4_5,
		NEW_ACHIEVEMENT_4_6,
		NEW_ACHIEVEMENT_4_7,
		NEW_ACHIEVEMENT_4_8,
		NEW_ACHIEVEMENT_4_9,
		NEW_ACHIEVEMENT_4_10,
		NEW_ACHIEVEMENT_4_11
	}

	public class Achievement_t
	{
		public Achievement m_eAchievementID;

		public string m_strName;

		public string m_strDescription;

		public bool m_bAchieved;

		public Achievement_t(Achievement achievementID, string name, string desc)
		{
			m_eAchievementID = achievementID;
			m_strName = name;
			m_strDescription = desc;
			m_bAchieved = false;
		}
	}

	public static Achievement_t[] m_Achievements = new Achievement_t[40]
	{
		new Achievement_t(Achievement.ACHIEVEMENT_LUCY2, "Most important game element 'Jump'", "Jump!"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_3, "Is this really necessary?", "Jump, but 4 times."),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_4, "Clear the game on Expert Difficulty.", "Clear Expert Difficulty"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_5, "Clear the game with Azar.", "Hollowed Sword!"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_6, "Clear the game with Joey.", "Master Alchemist"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_7, "Clear the game with Lian.", "Parry Master"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_8, "Clear the game with Miss Chain.", "Burnnn!"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_9, "Clear the game with Pressel.", "Almighty Pressel..."),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_10, "Clear the game with Trisha", "Shadow"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_11, "Clear the game with Hein.", "Fake Madness"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_12, "Clear the game with Iron Heart", "You Shall Not Pass!"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_13, "Clear the game with Silverstein.", "Sharpshooter"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_14, "Clear the game with Sizz.", "So, is her name Eve?"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_15, "Clear the game with Charon.", "Little Evil(?) Friend"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_16, "Clear the game with Phoenix.", "*Burps*"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_17, "Clear the game with Narhan.", "Master Psychologist"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_18, "Clear the game with Huz.", "That Sound's Perfect"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_19, "Clear the game with Selena & Helia.", "Perfect Rotation"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_20, "Clear the game with Johan", "War of Arrows"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_22, "Clear the game with Ilya", "Power of Frost, Thunder, and Vodka"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_23, "", "Lucy's Adventure"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_24, "", "All Random"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_25, "", "Everything is Once"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_26, "", "Lone but not Lonely Wolf"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_27, "", "Quick Building"),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_28, "Clear the game with Leryn.", ""),
		new Achievement_t(Achievement.BloodMist_1, "BloodMist 1", ""),
		new Achievement_t(Achievement.BloodMist_2, "BloodMist 2", ""),
		new Achievement_t(Achievement.BloodMist_3, "BloodMist 3", ""),
		new Achievement_t(Achievement.BloodMist_4, "BloodMist 4", ""),
		new Achievement_t(Achievement.BloodMist_5, "BloodMist 4 Clear", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_1_29, "Clear the game with Momori.", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_4, "Get First FriendShip.", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_5, "BestFriend", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_6, "the cuteness of the investigators", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_7, "Happiness in the cage", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_8, "True End.", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_9, "After World.", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_10, "Everyone likes Lucy.", ""),
		new Achievement_t(Achievement.NEW_ACHIEVEMENT_4_11, "Everyone loves Lucy.", "")
	};

	private CGameID m_GameID;

	private bool m_bRequestedStats;

	private static bool m_bStatsValid;

	private float m_flGameFeetTraveled;

	private float m_ulTickCountGameStart;

	private double m_flGameDurationSeconds;

	protected Callback<UserStatsReceived_t> m_UserStatsReceived;

	protected Callback<UserAchievementStored_t> m_UserAchievementStored;

	private void OnEnable()
	{
		if (SteamManager.Initialized)
		{
			m_GameID = new CGameID(SteamUtils.GetAppID());
			if (m_UserStatsReceived == null)
			{
				m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
			}
			if (m_UserAchievementStored == null)
			{
				m_UserAchievementStored = Callback<UserAchievementStored_t>.Create(OnAchievementStored);
			}
			m_bRequestedStats = false;
			m_bStatsValid = false;
		}
	}

	private void OnDestroy()
	{
		if (m_UserStatsReceived != null)
		{
			m_UserStatsReceived.Dispose();
			m_UserStatsReceived = null;
		}
		if (m_UserAchievementStored != null)
		{
			m_UserAchievementStored.Dispose();
			m_UserAchievementStored = null;
		}
	}

	private void Update()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		if (!m_bRequestedStats)
		{
			if (!SteamManager.Initialized)
			{
				m_bRequestedStats = true;
				return;
			}
			bool bRequestedStats = SteamUserStats.RequestCurrentStats();
			m_bRequestedStats = bRequestedStats;
		}
		_ = m_bStatsValid;
	}

	public void AddDistanceTraveled(float flDistance)
	{
		m_flGameFeetTraveled += flDistance;
	}

	public static void UnlockAchievement(Achievement_t achievement)
	{
		try
		{
			if (achievement != null && SteamManager.Initialized)
			{
				if (!m_bStatsValid)
				{
					achievement.m_bAchieved = true;
				}
				else if (!achievement.m_bAchieved)
				{
					achievement.m_bAchieved = true;
					SteamUserStats.SetAchievement(achievement.m_eAchievementID.ToString());
					SteamUserStats.StoreStats();
				}
			}
		}
		catch
		{
		}
	}

	public static void LockAchievement(Achievement_t achievement)
	{
		achievement.m_bAchieved = false;
		SteamUserStats.SetAchievement(achievement.m_eAchievementID.ToString());
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if ((ulong)m_GameID != pCallback.m_nGameID)
		{
			return;
		}
		if (pCallback.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogWarning("[Steam] RequestCurrentStats failed: " + pCallback.m_eResult);
			return;
		}
		m_bStatsValid = true;
		bool flag = false;
		for (int i = 0; i < m_Achievements.Length; i++)
		{
			Achievement_t achievement_t = m_Achievements[i];
			if (achievement_t == null || !achievement_t.m_bAchieved)
			{
				continue;
			}
			try
			{
				if (SteamUserStats.SetAchievement(achievement_t.m_eAchievementID.ToString()))
				{
					flag = true;
				}
			}
			catch
			{
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			SteamUserStats.StoreStats();
		}
		catch
		{
		}
	}

	private void OnAchievementStored(UserAchievementStored_t pCallback)
	{
		if ((ulong)m_GameID == pCallback.m_nGameID)
		{
			if (pCallback.m_nMaxProgress == 0)
			{
				Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' unlocked!");
				return;
			}
			Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' progress callback, (" + pCallback.m_nCurProgress + "," + pCallback.m_nMaxProgress + ")");
		}
	}
}
