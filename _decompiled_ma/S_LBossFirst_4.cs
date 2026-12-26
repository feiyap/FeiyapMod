using System.Collections.Generic;
using GameDataEditor;

public class S_LBossFirst_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind(GDEItemKeys.SkillExtended_LBossFirst_Sword) != null)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].Except();
		}
	}
}
