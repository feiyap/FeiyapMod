using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_LBossFirst_Phase3_Summon_P : Buff, IP_Dead
{
	public B_LBossFirst_Phase3_Main Phase3Main;

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Main))
			{
				Phase3Main = BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Phase3_Main) as B_LBossFirst_Phase3_Main;
				Phase3Main.MainSummon.Add(BChar);
			}
		}
		if (Phase3Main.BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_Laststand_T))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_DuelistWill, BChar);
		}
		if (Phase3Main.BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_WasteSkill_T))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_WasteSkill_T_0, BChar);
		}
		if (Phase3Main.BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_TargetDamage_T))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_TargetDamage_T_0, BChar);
		}
		if (Phase3Main.BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_Stun_T))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_Stun_T_0, BChar);
		}
		if (Phase3Main.BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_AllDamage_T))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_AllDamage_T_0, BChar);
		}
	}

	public void Dead()
	{
		if (!BattleEvent_LBFirst.StopBattle)
		{
			BattleSystem.DelayInputAfter(Summon());
		}
	}

	public IEnumerator Summon()
	{
		yield return new WaitForFixedUpdate();
		if (!BattleEvent_LBFirst.StopBattle)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemy(GDEItemKeys.Enemy_LBossFirst_Summons_1_0, LBossFirst_Sword.SwordPosSet(GDEItemKeys.Enemy_LBossFirst_Summons_1_0), LBossFirst_Sword.PositionChange));
		}
	}
}
