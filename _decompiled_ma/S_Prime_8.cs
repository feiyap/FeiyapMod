using System.Collections.Generic;

public class S_Prime_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar Target in Targets)
		{
			foreach (Buff buff in Target.Buffs)
			{
				buff.BarrierHP *= 2;
			}
		}
	}
}
