using System;
using GameDataEditor;

[Serializable]
public class SR_BattlePriest : SpecialRule
{
	public override void GameSetting()
	{
		base.GameSetting();
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S3_PharosLeader);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S2_TimeEater);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S2_MainBoss_Luby);
		RuleChange.EndisStage4 = true;
	}

	public override void AllSkillAddExtended(Skill MainSkill)
	{
		if (MainSkill.Master != null && MainSkill.Master.Info.Ally && (MainSkill.IsDamage || MainSkill.IsHeal) && MainSkill.ExtendedFind("Extended_BattlePriest") == null)
		{
			MainSkill.ExtendedAdd(new Extended_BattlePriest());
		}
	}

	public override void ChellangeClear()
	{
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[21]);
		}
		base.ChellangeClear();
	}
}
