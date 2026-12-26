using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_DeathBringer_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<BattleChar> list = new List<BattleChar>();
		List<BattleChar> list2 = new List<BattleChar>();
		list2.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		for (int i = 0; i < 2; i++)
		{
			if (list2.Count != 0)
			{
				BattleChar item = list2.Random(BChar.GetRandomClass().Main);
				list.Add(item);
				list2.Remove(item);
			}
		}
		foreach (BattleChar item2 in list)
		{
			item2.BuffAdd(GDEItemKeys.Buff_B_Deathbringer_0_T, BChar);
		}
	}
}
