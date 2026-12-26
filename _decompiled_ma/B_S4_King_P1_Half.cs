using System.Collections.Generic;
using GameDataEditor;

public class B_S4_King_P1_Half : Buff, IP_SkillUse_User
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusStat.invincibility = true;
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2Start)
		{
			SelfDestroy();
		}
	}
}
