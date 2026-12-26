using System.Collections.Generic;
using GameDataEditor;

public class B_Golem_S_0 : Buff, IP_PlayerTurn, IP_SkillUse_User
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (base.StackNum * 25).ToString());
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_Golem_3)
		{
			PlusPerStat.Damage = base.StackNum * 25;
		}
	}

	public void Turn()
	{
		PlusPerStat.Damage = 0;
	}
}
