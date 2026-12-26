using System.Collections.Generic;

public class S_Mement_7 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		int num = 0;
		for (int i = 0; i < BChar.MyTeam.Skills.Count; i++)
		{
			if (BChar.MyTeam.Skills[i] != MySkill)
			{
				num++;
			}
		}
		SkillBasePlus.Target_BaseDMG = (int)((double)num * 0.18 * (double)BChar.GetStat.atk);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		for (int i = 0; i < BChar.MyTeam.Skills.Count; i++)
		{
			if (BChar.MyTeam.Skills[i] != MySkill)
			{
				num++;
			}
		}
		SkillBasePlus.Target_BaseDMG = (int)((float)num * 0.18f * BChar.GetStat.atk);
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.18f)).ToString());
	}
}
