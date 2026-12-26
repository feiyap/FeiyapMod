using System.Collections.Generic;
using GameDataEditor;

public class S_MBoss2_1_3 : Skill_Extended, IP_TargetAI
{
	public List<string> temp => temp;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count; i++)
		{
			if (!BattleSystem.instance.AllyTeam.AliveChars_Vanish[i].BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
			{
				continue;
			}
			list.Add(BattleSystem.instance.AllyTeam.AliveChars_Vanish[i]);
			if (BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count >= 2)
			{
				if (i == 0)
				{
					list.Add(BattleSystem.instance.AllyTeam.AliveChars_Vanish[BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count - 1]);
				}
				else
				{
					list.Add(BattleSystem.instance.AllyTeam.AliveChars_Vanish[i - 1]);
				}
			}
			break;
		}
		if (list.Count != 0)
		{
			return list;
		}
		return null;
	}
}
