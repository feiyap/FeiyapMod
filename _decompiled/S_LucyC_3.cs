using System.Collections.Generic;

public class S_LucyC_3 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlus.Target_BaseDMG = (int)((float)BattleSystem.instance.AllyTeam.TurnUseWaitNum * (BChar.GetStat.atk * 0.5f));
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SkillBasePlus.Target_BaseDMG = (int)((float)BattleSystem.instance.AllyTeam.TurnUseWaitNum * (BChar.GetStat.atk * 0.5f));
		base.SkillUseSingle(SkillD, Targets);
	}
}
