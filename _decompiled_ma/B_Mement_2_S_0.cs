using System.Collections.Generic;
using GameDataEditor;

public class B_Mement_2_S_0 : Buff, IP_SkillUse_User
{
	public Buff Mainbuff;

	public override void Init()
	{
		base.Init();
		PlusStat.PlusMPUse.PlusMP_Fixed = -1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Mement_2_S))
		{
			SelfDestroy();
		}
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.BasicSkill)
		{
			Mainbuff.SelfStackDestroy();
		}
	}
}
