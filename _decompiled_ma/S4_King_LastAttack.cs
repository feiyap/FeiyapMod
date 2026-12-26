using System.Collections.Generic;
using GameDataEditor;

public class S4_King_LastAttack : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		CanUseStun = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].Info.KeyData == GDEItemKeys.Enemy_S4_King_0)
		{
			IsDamage = true;
			PlusSkillStat.Penetration = 100f;
			SkillBasePlus.Target_BaseDMG = 9999;
			(Targets[0].BuffReturn(GDEItemKeys.Buff_P_S4_King) as P_King).LastAttkacted = true;
		}
	}
}
