using System.Collections.Generic;
using GameDataEditor;

public class B_Control_P : Buff, IP_SkillUse_User
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -3 * base.StackNum;
		PlusStat.crihit = 3 * base.StackNum;
	}

	public override void Init()
	{
		base.Init();
	}

	public static bool UnknownTarget(GDESkillData skilldata)
	{
		if (skilldata.UnknownTarget)
		{
			return true;
		}
		return false;
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		SelfStackDestroy();
	}
}
