using System;
using System.Collections.Generic;

public class Extended_Priest_5 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", "20%");
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Predicate<Skill> filter = (Skill s) => s.IsDamage;
		BattleSystem.DelayInput(P_Priest._Oracle(BChar, isClickDiscard: false, Del, filter));
	}

	public static void Del(SkillButton Mybutton)
	{
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.IgnoreTaunt = true;
		skill_Extended.Traking = true;
		skill_Extended.PlusSkillStat.HIT_DEBUFF = 20f;
		skill_Extended.PlusSkillStat.HIT_DOT = 20f;
		Mybutton.Myskill.ExtendedAdd(skill_Extended);
	}
}
