using System.Collections.Generic;
using GameDataEditor;

public class B_Sizz_0_T : Buff, IP_SkillUse_User
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (20 * base.StackNum).ToString());
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.IsDamage && (BChar.BuffFind(GDEItemKeys.Buff_P_Sizz_0) || BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T)) && Targets.Count == 1 && !SkillD.PlusHit && ((BChar.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0).AttackC || BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T)))
		{
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.PlusSkillPerStat.Damage = 20 * base.StackNum;
			SkillD.ExtendedAdd(skill_Extended);
		}
	}
}
