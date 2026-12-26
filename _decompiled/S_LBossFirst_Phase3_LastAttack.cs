using System.Collections.Generic;
using GameDataEditor;

public class S_LBossFirst_Phase3_LastAttack : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		CanUseStun = true;
	}

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.KeyData == GDEItemKeys.Enemy_LBossFirst)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!(Targets[0].Info.KeyData == GDEItemKeys.Enemy_LBossFirst) || BattleEvent_LBFirst.MainP.Phase != 3)
		{
			return;
		}
		IsDamage = true;
		PlusSkillStat.Penetration = 100f;
		SkillBasePlus.Target_BaseDMG = 9999;
		(Targets[0].BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Phase3_Main) as B_LBossFirst_Phase3_Main).lastattack = true;
		(Targets[0].BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Phase3_Main) as B_LBossFirst_Phase3_Main).PlusStat.invincibility = false;
		Targets[0].Info.ForceGetStat();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Info.KeyData != GDEItemKeys.Enemy_LBossFirst)
			{
				BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Dead();
			}
		}
	}
}
