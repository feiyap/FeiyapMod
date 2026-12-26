using System;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

[Serializable]
public class SR_Solo : SpecialRule, IP_BattleStart_Ones, IP_LevelUp, IP_StageStart
{
	public bool LucyS;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
	}

	public override void GameSetting()
	{
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_3));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_2));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_14));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_13));
		RuleChange.CharacterSkillMin = 10;
		RuleChange.PlusMana = 1;
		RuleChange.PartyManaUnlock = true;
		PlusStat.RES_CC = 85f;
		RuleChange.PlusFirstTurnDraw = 2;
		RuleChange.SkillBookPlusNum = 1;
		RuleChange.CantNewPartymember = true;
		RuleChange.CharacterRareSkillInfinityGet = true;
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S3_PharosLeader);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S3_TheLight);
		RuleChange.BanBoss.Add(GDEItemKeys.EnemyQueue_Queue_S2_TimeEater);
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_SwordSanctuary);
		RuleChange.EndisStage4 = true;
		PlayData.TSavedata.Party[0].Equip.Add(null);
	}

	public override PickSetting PickSetting()
	{
		return new PickSetting
		{
			BanCharacter = 
			{
				GDEItemKeys.Character_Phoenix,
				GDEItemKeys.Character_TW_Blue,
				GDEItemKeys.Character_TW_Red
			},
			MaxParty = 1
		};
	}

	public void LevelUp()
	{
		if (!LucyS)
		{
			LucyS = true;
			return;
		}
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

	public void StageStart()
	{
		PlayData.TSavedata.EnemyQueueList.Add(GDEItemKeys.EnemyQueue_CrimsonQueue_E_4);
	}

	public override void ChellangeClear()
	{
		base.ChellangeClear();
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[23]);
		}
	}
}
