using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class Magiclamp : PassiveItemBase, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void TurnEnd()
	{
		if (BattleSystem.instance.AllyTeam.AP < 1)
		{
			return;
		}
		ShinyEffect();
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User != "" && item.Category.Key != GDEItemKeys.SkillCategory_LucySkill && item.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && !item.NoDrop && !item.Lock)
			{
				GDECharacterData gDECharacterData = new GDECharacterData(item.User);
				if (!(item.KeyID == GDEItemKeys.Skill_S_Phoenix_6) && !(item.Key == GDEItemKeys.Skill_S_Phoenix_6) && gDECharacterData != null && Misc.IsUseableCharacter(gDECharacterData.Key))
				{
					list.Add(item);
				}
			}
		}
		BattleChar battleChar = BattleSystem.instance.AllyList.Random(BattleRandom.PassiveItem);
		Skill skill = Skill.TempSkill(list.Random(BattleRandom.PassiveItem).Key, battleChar, battleChar.MyTeam);
		skill.FreeUse = true;
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(battleChar, skill, Debuff: false, Quick: false, UseButton: false));
	}
}
