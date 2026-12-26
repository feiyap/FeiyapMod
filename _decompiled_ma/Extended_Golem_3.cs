using System.Collections.Generic;

public class Extended_Golem_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < BChar.BattleInfo.AllyTeam.Skills.Count; i++)
		{
			foreach (Skill_Extended allExtended in BChar.BattleInfo.AllyTeam.Skills[i].AllExtendeds)
			{
				if (allExtended is Extended_Golem_P_0)
				{
					BChar.BattleInfo.AllyTeam.Skills[i].Delete();
					i--;
					break;
				}
			}
		}
	}
}
