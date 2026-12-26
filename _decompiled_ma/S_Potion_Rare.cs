using System.Collections.Generic;
using GameDataEditor;

public class S_Potion_Rare : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLRARESKILLLIST)
		{
			if (item.User == Targets[0].Info.KeyData && !item.NoDrop)
			{
				list.Add(item);
			}
		}
		Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).Key, Targets[0], Targets[0].MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}
