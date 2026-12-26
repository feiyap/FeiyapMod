using System.Collections.Generic;

public class Extended_BarrierMachine : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].MyTeam.partybarrier.BarrierHP += 24;
	}
}
