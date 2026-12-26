using System.Collections.Generic;

public class Extended_MBoss2_0_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		((BChar as BattleEnemy).Ai as AI_MBoss2_0_0).Ready = 0;
	}
}
