using System.Collections.Generic;

public class S_Momori_1 : Skill_Momori
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Buff buff in Targets[0].Buffs)
		{
			if (buff.BuffData.TauntStat)
			{
				buff.SelfDestroy();
			}
		}
		List<S_Momori_P> momoriPskill = GetMomoriPskill();
		int num = 0;
		if (num < momoriPskill.Count)
		{
			momoriPskill[num].SaveDMG = 0;
			momoriPskill[num].MySkill.MyButton.Waste();
		}
	}

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget is BattleEnemy && (ExceptTarget as BattleEnemy).istaunt)
		{
			return false;
		}
		if (!(ExceptTarget is BattleEnemy))
		{
			return false;
		}
		return true;
	}
}
