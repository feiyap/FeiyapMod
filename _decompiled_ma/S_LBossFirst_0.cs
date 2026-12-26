using System.Collections.Generic;

public class S_LBossFirst_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInputAfter(LBossFirst_Sword.MakeNewSword());
	}
}
