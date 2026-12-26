using System.Collections.Generic;

public class B_Public_23 : Buff, IP_SkillUse_User
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)Misc.PerToNum(base.Usestate_L.GetStat.reg, 40f)).ToString()).ToString();
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.BasicSkill)
		{
			BChar.Heal(base.Usestate_L, base.Usestate_L.GetStat.reg, 40, 0, (int)base.Usestate_L.GetStat.cri);
			SelfStackDestroy();
		}
	}
}
