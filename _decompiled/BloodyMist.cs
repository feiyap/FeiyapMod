using System;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class BloodyMist : SpecialRule, IP_BattleEnd, IP_BattleEndField, IP_TurnEnd, IP_BattleStart_Ones, IP_SomeOneDead, IP_BattleEndRewardChange, IP_BlockShuffleDeck
{
	public int Level;

	public int CurseCardNum;

	public bool Dropartifactpouch;

	public bool Level4DoubleBoss;

	public int Level3_Option = -1;

	private int AddedNum;

	public bool BeforeClearCampUI;

	public static string LV1_Advantage => string.Format(ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum, 1) + "\n" + ScriptLocalization.UI_Tooltip.BMist_DEffect_1;

	public static string LV2_Advantage => string.Format(ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum, 1) + "\n" + ScriptLocalization.UI_Tooltip.BMist_DEffect_1 + "\n" + ScriptLocalization.UI_Tooltip_BMist.OverlapSkillLimit + "\n" + ScriptLocalization.UI_Tooltip_BMist.GetSkillBook;

	public static string LV3_Advantage => string.Format(ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum, 1) + "\n" + ScriptLocalization.UI_Tooltip.BMist_DEffect_1;

	public static string LV4_Advantage => string.Format(ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum, 1) + "\n" + ScriptLocalization.UI_Tooltip.BMist_DEffect_2;

	public static string LV1_Penalty => ScriptLocalization.UI_Tooltip_BMist.IncreaseHpAndPrice;

	public static string LV2_Penalty => ScriptLocalization.UI_Tooltip_BMist.CharacterSkillMin + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill + "\n" + ScriptLocalization.UI_Tooltip_BMist.CursedBattlePlus;

	public static string LV3_Penalty
	{
		get
		{
			if (PlayData.TSavedata.bMist != null)
			{
				if (PlayData.TSavedata.bMist.Level3_Option == -1)
				{
					return ScriptLocalization.UI_Tooltip_BMist.CantShuffle + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill + "\n" + ScriptLocalization.UI_Tooltip_BMist.SelectOption + "\n - " + ScriptLocalization.UI_Tooltip_BMist.NotDeadButDamageAll + "\n - " + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill_Select;
				}
				if (PlayData.TSavedata.bMist.Level3_Option == 0)
				{
					return ScriptLocalization.UI_Tooltip_BMist.CantShuffle + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill + "\n" + ScriptLocalization.UI_Tooltip_BMist.NotDeadButDamageAll;
				}
				return ScriptLocalization.UI_Tooltip_BMist.CantShuffle + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill_Select;
			}
			return ScriptLocalization.UI_Tooltip_BMist.CantShuffle + "\n" + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill + "\n" + ScriptLocalization.UI_Tooltip_BMist.SelectOption + "\n - " + ScriptLocalization.UI_Tooltip_BMist.NotDeadButDamageAll + "\n - " + ScriptLocalization.UI_Tooltip_BMist.PlusBMistSkill_Select;
		}
	}

	public static string LV4_Penalty => ScriptLocalization.UI_Tooltip.BMist4;

	public override void Init()
	{
		base.Init();
	}

	public void BattleEnd()
	{
		RuleChange.Shuffle = false;
		if (FieldSystem.instance.BossBattle && PlayData.TSavedata.StageNum == 4 && Level >= 4 && Dropartifactpouch && !Level4DoubleBoss)
		{
			FieldSystem instance = FieldSystem.instance;
			instance.BattleAfterDelegate = (FieldSystem.BattleAfterDel)Delegate.Combine(instance.BattleAfterDelegate, new FieldSystem.BattleAfterDel(DoubleBattle));
		}
	}

	public void BattleEndField()
	{
		RuleChange.Shuffle = false;
		if (FieldSystem.instance.BossBattle && PlayData.BattleQueue != GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1 && PlayData.BattleQueue != GDEItemKeys.EnemyQueue_LBossFirst_Queue && PlayData.BattleQueue != GDEItemKeys.EnemyQueue_LBossFirst_OnlyDefeatQueue && PlayData.BattleQueue != GDEItemKeys.EnemyQueue_Queue_S4_King && (PlayData.TSavedata.StageNum != 4 || Level < 4 || !Dropartifactpouch))
		{
			FieldSystem.DelayInput(BattleEndReward());
		}
	}

	public void BattleEndRewardChange()
	{
		if (!BattleSystem.instance.BossBattle || PlayData.TSavedata.StageNum != 4 || Level < 4 || !Dropartifactpouch || !Level4DoubleBoss)
		{
			return;
		}
		List<ItemBase> list = new List<ItemBase>();
		if (BattleSystem.instance.Reward.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Consume_Bread) != null)
		{
			list.Add(BattleSystem.instance.Reward.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Consume_Bread));
		}
		BattleSystem.instance.Reward.Clear();
		BattleSystem.instance.Reward.AddRange(list);
		FieldSystem.DelayInput(BattleEndReward());
	}

	public IEnumerator BattleEndReward()
	{
		if (SaveManager.NowData.storydata.JohanQuestProgress != 3)
		{
			yield return new WaitForSecondsRealtime(0.2f);
			yield return new WaitUntil(() => !UIManager.GetIsdialogue);
			if (PlayData.TSavedata.StageNum == 4 && Level >= 4 && Dropartifactpouch)
			{
				if (Level4DoubleBoss)
				{
					InventoryManager.Reward(new List<ItemBase>
					{
						ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch),
						ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy)
					});
					Dropartifactpouch = false;
				}
			}
			else if (Dropartifactpouch)
			{
				Dropartifactpouch = false;
				InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
			}
		}
		yield return null;
	}

	public void DoubleBattle()
	{
		Level4DoubleBoss = true;
		if (SaveManager.NowData.storydata.JohanQuestProgress == 3)
		{
			UIManager.inst.StartCoroutine(Co_JohanQuestDel());
		}
		FieldSystem.instance.BattleStart(StageSystem.BossKeyReturn().Random(RandomClassKey.Boss), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false);
	}

	private IEnumerator Co_JohanQuestDel()
	{
		yield return new WaitForSeconds(0.1f);
		FieldSystem.instance.BattleAfterDelegate = StageSystem.instance.JohanQuestBattleAfter;
	}

	public void TurnEnd()
	{
		RuleChange.Shuffle = false;
	}

	public void IncreaseLevel()
	{
		Level++;
		BeforeClearCampUI = true;
		if (SaveManager.Difficalty == 2)
		{
			if (SaveManager.NowData.statistics.BestBloodmistinExpert <= Level)
			{
				SaveManager.NowData.statistics.BestBloodmistinExpert = Level;
			}
		}
		else if (SaveManager.NowData.statistics.BestBloodmistinNomal <= Level)
		{
			SaveManager.NowData.statistics.BestBloodmistinNomal = Level;
		}
		Dropartifactpouch = true;
		if (SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains("BloodyMistLV4"))
		{
			if (Level > 4)
			{
				Level = 4;
			}
		}
		else if (Level > 3)
		{
			Level = 3;
		}
		switch (Level)
		{
		case 1:
			RuleChange.EnemyPerStat.MaxHP = 25;
			RuleChange.StorePricePer = 25;
			RuleChange.OverlapSkillLimit = 2;
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[26]);
			}
			break;
		case 2:
			RuleChange.CharacterSkillMin = 6;
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (item.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
				{
					item.SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
				}
				else if (item.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
				{
					item.SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
				}
				else if (item.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
				{
					item.SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
				}
			}
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 2));
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Transcendence_Main);
			RuleChange.OverlapSkillLimit = 3;
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[27]);
			}
			break;
		case 3:
			RuleChange.UseShuffleLimit = true;
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Transcendence_Main);
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[28]);
			}
			break;
		case 4:
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[29]);
			}
			break;
		}
		PlayData.TSavedata.ArkPassivePlus++;
		PlayData.TSavedata.Passive_Itembase.Add(null);
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (Level < 3)
		{
			return;
		}
		switch (Level3_Option)
		{
		case 0:
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_BloodyMist_ShareDamage, BattleSystem.instance.AllyTeam.LucyAlly);
			break;
		case 1:
		{
			if (PlayData.TSavedata.Party.Count < 4)
			{
				int num = 4 - PlayData.TSavedata.Party.Count;
				AddBloodMistToDeck(num);
				break;
			}
			int num2 = 0;
			foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
			{
				if (@char.IsDead)
				{
					num2++;
				}
			}
			if (num2 > 0)
			{
				AddBloodMistToDeck(num2);
			}
			break;
		}
		}
	}

	private void AddBloodMistToDeck(int num)
	{
		AddedNum = num;
		for (int i = 0; i < num; i++)
		{
			BattleSystem.instance.AllyTeam.Skills_Deck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Transcendence_Main, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
		}
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (Level >= 3 && Level3_Option == 1 && DeadChar.Info.Ally)
		{
			AddBloodMistToDeck(1);
		}
	}

	public void BlockShuffle(ref bool isBlock)
	{
		if (!isBlock && RuleChange.UseShuffleLimit)
		{
			if (RuleChange.Shuffle)
			{
				isBlock = true;
			}
			RuleChange.Shuffle = true;
		}
	}
}
