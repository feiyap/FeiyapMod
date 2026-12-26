using System.Collections.Generic;

public class SkillExtended_ShadowPriest_2 : SkillExtended_ShadowPriest
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = 0;
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		SkillBasePlusPreview.Target_BaseDMG = 0;
		int num = 0;
		foreach (Buff buff in BChar.Buffs)
		{
			int num2 = GetRemainTime(buff);
			if (buff.TimeUseless || num2 > 4)
			{
				num2 = 4;
			}
			num += buff.DotDMGView() * num2;
		}
		foreach (Buff buff2 in Char.Buffs)
		{
			int num3 = GetRemainTime(buff2);
			if (buff2.TimeUseless || num3 > 4)
			{
				num3 = 4;
			}
			num += buff2.DotDMGView() * num3;
		}
		SkillBasePlusPreview.Target_BaseDMG = num;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		foreach (Buff buff in BChar.Buffs)
		{
			int num2 = GetRemainTime(buff);
			if (buff.TimeUseless || num2 > 4)
			{
				num2 = 4;
			}
			num += buff.DotDMGView() * num2;
		}
		foreach (Buff buff2 in Targets[0].Buffs)
		{
			int num3 = GetRemainTime(buff2);
			if (buff2.TimeUseless || num3 > 4)
			{
				num3 = 4;
			}
			num += buff2.DotDMGView() * num3;
		}
		SkillBasePlus.Target_BaseDMG = num;
	}

	private int GetRemainTime(Buff buff)
	{
		int num = 0;
		foreach (StackBuff item in buff.StackInfo)
		{
			if (num <= item.RemainTime)
			{
				num = item.RemainTime;
			}
		}
		return num;
	}
}
