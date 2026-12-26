using System.Collections.Generic;

public class Extended_SmallBarrierMachine : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].MyTeam.partybarrier.BarrierHP += 12;
	}
}
