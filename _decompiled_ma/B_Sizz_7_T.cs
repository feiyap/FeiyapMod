using System.Collections.Generic;
using GameDataEditor;

public class B_Sizz_7_T : Buff, IP_SkillUse_PlayerTeam_BuffOnly
{
	public void SkillUsePlayer_Buff(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.IsDamage && Targets.Count == 1 && !SkillD.PlusHit)
		{
			if (SkillD.Master.BuffFind(GDEItemKeys.Buff_P_Sizz_0) && (SkillD.Master.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0).AttackC)
			{
				Extended_Cri100 extended = new Extended_Cri100();
				SkillD.ExtendedAdd(extended);
			}
			else if (SkillD.Master.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
			{
				Extended_Cri100 extended2 = new Extended_Cri100();
				SkillD.ExtendedAdd(extended2);
			}
		}
	}
}
