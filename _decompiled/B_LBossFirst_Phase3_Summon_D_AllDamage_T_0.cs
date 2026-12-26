using System.Collections;
using UnityEngine;

public class B_LBossFirst_Phase3_Summon_D_AllDamage_T_0 : Buff, IP_Dead
{
	private bool flag;

	public void Dead()
	{
		if (!flag && !BattleEvent_LBFirst.StopBattle)
		{
			flag = true;
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (!BattleEvent_LBFirst.StopBattle)
		{
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				BattleSystem.instance.AllyTeam.AliveChars[i].Damage(BattleSystem.instance.DummyCharEnemy, 1, Cri: false);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
