using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class SR_Ones : SpecialRule, IP_BattleStart_Ones, IP_ManaUp
{
	private static List<string> _ExceptSkill_List = new List<string>
	{
		GDEItemKeys.Skill_S_Mement_P,
		GDEItemKeys.Skill_S_Phoenix_P_1
	};

	public static List<string> ExceptSkill_List => _ExceptSkill_List;

	public override void GameSetting()
	{
		base.GameSetting();
		RuleChange.CharacterRareSkillInfinityGet = true;
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S3_PharosLeader);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S2_TimeEater);
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_BlackMarket);
		RuleChange.OverlapSkillLimit = 99;
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (Ins.BossBattle)
		{
			Ins.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare));
		}
		else
		{
			Ins.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
		}
	}

	public void ManaUp()
	{
		List<string> obj = new List<string>
		{
			PlayData.LucyRandomSkill(),
			PlayData.LucyRandomSkill()
		};
		List<Skill> list = new List<Skill>();
		foreach (string item in obj)
		{
			list.Add(Skill.TempSkill(item, PlayData.BattleLucy, PlayData.TempBattleTeam));
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: true, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}

	public override void AllSkillAddExtended(Skill MainSkill)
	{
		if (MainSkill.Master != null && MainSkill.Master.Info.Ally && !ExceptSkill_List.Contains(MainSkill.MySkill.KeyID))
		{
			MainSkill.ExtendedAdd_Battle(new Ex_SR_Ones());
		}
	}

	public override void ChellangeClear()
	{
		base.ChellangeClear();
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[22]);
		}
	}
}
