using System.Collections.Generic;

public class S_TW_Blue_8 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlusPreview.Target_BaseDMG = 0;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.9f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
		list.Remove(SkillD);
		if (list.Count == 0)
		{
			return;
		}
		if (list[0] != null)
		{
			foreach (Skill_Extended allExtended in list[0].AllExtendeds)
			{
				allExtended.FixedUpdate();
			}
		}
		int num = list[0].AP;
		if (num >= 3)
		{
			num = 3;
		}
		SkillBasePlus.Target_BaseDMG = (int)((float)num * (BChar.GetStat.reg * 0.9f));
	}
}
