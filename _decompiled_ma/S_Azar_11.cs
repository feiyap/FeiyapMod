using System.Collections.Generic;

public class S_Azar_11 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Extended_Azar_0.AzarSwordAdd_InOder(BChar, MySkill, 1);
	}
}
