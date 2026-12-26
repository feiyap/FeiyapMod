using System.Collections.Generic;

public class S_Queen_8 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.45f)).ToString());
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		List<Buff> buffs = Char.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: false);
		int num = 0;
		foreach (Buff item in buffs)
		{
			num += item.StackNum;
		}
		SkillBasePlusPreview.Target_BaseDMG = (int)((float)num * (BChar.GetStat.atk * 0.45f));
		base.Special_PointerEnter(Char);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: false);
		int num = 0;
		foreach (Buff item in buffs)
		{
			num += item.StackNum;
		}
		SkillBasePlus.Target_BaseDMG = (int)((float)num * (BChar.GetStat.atk * 0.45f));
	}
}
