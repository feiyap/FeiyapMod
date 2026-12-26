using System.Collections.Generic;

public class S_Azar_13_OnlyTutorial : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Azar_Ex_0.SwordAdd(BChar, 2);
	}
}
