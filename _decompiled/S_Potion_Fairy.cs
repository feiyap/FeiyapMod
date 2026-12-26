using System.Collections.Generic;
using GameDataEditor;

public class S_Potion_Fairy : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (!(item.User != "") || !(item.Category.Key != GDEItemKeys.SkillCategory_LucySkill) || !(item.Category.Key != GDEItemKeys.SkillCategory_DefultSkill) || item.NoDrop || item.Lock)
			{
				continue;
			}
			GDECharacterData gDECharacterData = new GDECharacterData(item.User);
			if (!(item.KeyID == GDEItemKeys.Skill_S_Phoenix_6) && !(item.Key == GDEItemKeys.Skill_S_Phoenix_6) && gDECharacterData != null)
			{
				if (!gDECharacterData.Lock)
				{
					list.Add(item);
				}
				else if (SaveManager.IsUnlock(item.User, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					list.Add(item);
				}
			}
		}
		BattleChar battleChar = Targets[0];
		Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).Key, battleChar, battleChar.MyTeam);
		skill.FreeUse = true;
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(battleChar, skill, Debuff: false, Quick: false, UseButton: false));
	}
}
