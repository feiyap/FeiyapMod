using System.Collections.Generic;

public class S_Momori_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar Target in Targets)
		{
			if (Target.HP < Target.Recovery)
			{
				int num = Target.Recovery - Target.HP;
				Target.Heal(BChar, num, Cri: false);
				BattleSystem.DelayInput(P_Momori.MomoriPAdd(BChar, num));
			}
		}
	}
}
