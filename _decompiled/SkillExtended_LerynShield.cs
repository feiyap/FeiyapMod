using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_LerynShield : Skill_Extended
{
	private int Shield;

	public int AddShield;

	private int parcent;

	public BuffTag MainBuff;

	public int Percent
	{
		get
		{
			return parcent;
		}
		set
		{
			parcent = value;
			if (MainBuff != null)
			{
				MainBuff.BuffData.Barrier = BattleChar.CalculationResult(BChar.GetStat.reg, parcent, MySkill.PlusSkillPerStat.Heal);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		IsHeal = true;
		BuffTag buffTag = new BuffTag();
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_P_Leryn_0).ShallowClone();
		buffTag.User = BChar;
		TargetBuff.Add(buffTag);
		MainBuff = buffTag;
		AddShieldPersent();
	}

	public virtual void AddShieldPersent()
	{
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.reg, Percent)).ToString());
	}

	public string BaseDescExtended(string desc)
	{
		return base.DescExtended(desc);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		TargetBuff.Clear();
		base.SkillUseSingle(SkillD, Targets);
		Shield = MainBuff.BuffData.Barrier;
		Shield += AddShield;
		if (Shield <= 0)
		{
			return;
		}
		foreach (BattleChar Target in Targets)
		{
			BuffAdd(Target, Shield);
		}
	}

	private void BuffAdd(BattleChar Target, int num)
	{
		if (!Target.BuffFind(GDEItemKeys.Buff_P_Leryn_0))
		{
			Buff buff = Target.BuffAdd(GDEItemKeys.Buff_P_Leryn_0, BChar);
			if ((buff as LerynMainBuff).Barrier >= 1)
			{
				(buff as LerynMainBuff).Barrier = 0;
			}
		}
		foreach (Buff buff2 in Target.Buffs)
		{
			if (buff2.BuffData.OriginalKey == GDEItemKeys.Buff_P_Leryn_0 || buff2.BuffData.Key == GDEItemKeys.Buff_P_Leryn_0)
			{
				(buff2 as LerynMainBuff).Barrier += num;
			}
		}
	}
}
