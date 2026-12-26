using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class TurquoiseHand : EquipBase, IP_PlayerTurn, IP_BattleStart_Ones
{
	private List<GDESkillData> SkillsList = new List<GDESkillData>();

	public void BattleStart(BattleSystem Ins)
	{
		SkillsList.Clear();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (!(item.User != "") || !(item.User != BChar.Info.KeyData) || !(item.Category.Key != GDEItemKeys.SkillCategory_LucySkill) || !(item.Category.Key != GDEItemKeys.SkillCategory_DefultSkill) || !(item.User != GDEItemKeys.Character_LucyC) || item.NoDrop || item.Lock)
			{
				continue;
			}
			GDECharacterData gDECharacterData = new GDECharacterData(item.User);
			if (!(item.KeyID == GDEItemKeys.Skill_S_Phoenix_6) && !(item.Key == GDEItemKeys.Skill_S_Phoenix_6) && gDECharacterData != null)
			{
				if (!gDECharacterData.Lock)
				{
					SkillsList.Add(item);
				}
				else if (SaveManager.IsUnlock(item.User, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					SkillsList.Add(item);
				}
			}
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HEALTaken = 15f;
		PlusStat.HIT_CC = 20f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
		PlusPerStat.MaxHP = 15;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1 || BattleSystem.instance.TurnNum == 2)
		{
			Skill skill = Skill.TempSkill(SkillsList.Random(RandomClassKey.AllSkill).Key, BChar, BChar.MyTeam);
			skill.ExtendedAdd(GDEItemKeys.SkillExtended_TurquoiseHand_EX);
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}
