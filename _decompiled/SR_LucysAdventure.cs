using GameDataEditor;

public class SR_LucysAdventure : SpecialRule
{
	public override PickSetting PickSetting()
	{
		return new PickSetting
		{
			BanCharacter = 
			{
				GDEItemKeys.Character_TW_Blue,
				GDEItemKeys.Character_TW_Red
			},
			MaxParty = 1
		};
	}

	public override void GameSetting()
	{
		FieldSystem.PartyAdd(new GDECharacterData(GDEItemKeys.Character_LucyC));
		RuleChange.PartyManaUnlock = true;
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S3_PharosLeader);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S2_TimeEater);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_Golem);
		RuleChange.NoSpring = true;
		PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_Memoryfragment);
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_BlackMarket);
		PlayData.TSavedata.LucySkills.Clear();
	}

	public override void ChellangeClear()
	{
		base.ChellangeClear();
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[20]);
		}
	}
}
