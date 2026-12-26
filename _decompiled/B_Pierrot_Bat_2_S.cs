using System.Collections.Generic;
using GameDataEditor;

public class B_Pierrot_Bat_2_S : Buff, IP_PlayerTurn, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Pierrot_Bat_0_T))
		{
			PlusPerStat.Damage = 40;
			PlusStat.hit = 10f;
		}
	}

	public void Turn()
	{
		PlusPerStat.Damage = 0;
		PlusStat.hit = 0f;
	}
}
