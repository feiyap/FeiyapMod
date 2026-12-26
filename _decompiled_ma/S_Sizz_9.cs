using System.Collections.Generic;

public class S_Sizz_9 : SizzSkill
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.4f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (base.ReturnBuff != null && base.ReturnBuff.Stack >= 2)
		{
			base.ReturnBuff.Stack = 1;
			SkillBasePlus.Target_BaseHeal = (int)(BChar.GetStat.reg * 0.4f);
		}
	}
}
