using System.Collections.Generic;

public class Extended_Hein_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BChar.MyTeam.Skills.Count != 0 && BChar.MyTeam.Skills[0] != MySkill)
		{
			BChar.MyTeam.Skills[0].Delete();
		}
	}
}
