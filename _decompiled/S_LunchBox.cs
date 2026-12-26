using System.Collections.Generic;

public class S_LunchBox : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.TargetForceHeal = true;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(aliveChar, 5f, Cri: false, Force: true);
		}
	}
}
