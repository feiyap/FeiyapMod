using System.Collections.Generic;
using GameDataEditor;

public class S_LucyC_5 : Skill_Extended
{
	public int Num
	{
		get
		{
			if (BattleSystem.instance != null)
			{
				foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
				{
					if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex) != null || skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex2) != null)
					{
						return skill.AP;
					}
				}
			}
			return 0;
		}
	}

	public override void Init()
	{
		base.Init();
		CanUseStun = true;
	}

	public override string DescExtended(string desc)
	{
		int num = Num;
		return base.DescExtended(desc).Replace("&a", num.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex) != null || skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex2) != null)
			{
				int aP = skill.AP;
				BattleSystem.instance.AllyTeam.AP += aP;
				BattleSystem.instance.AllyTeam.WaitCount += aP;
				BattleSystem.instance.AllyTeam.Draw(aP);
			}
		}
		foreach (Buff buff in Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true))
		{
			buff.SelfDestroy();
		}
	}
}
