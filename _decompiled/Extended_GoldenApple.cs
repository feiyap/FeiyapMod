using System.Collections.Generic;

public class Extended_GoldenApple : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].Heal(BChar, 25f, Cri: false, Force: true);
	}
}
