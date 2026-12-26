using System.Collections;
using UnityEngine;

public class P_LBossFirst_OnlyDefeat : Buff, IP_BattleStart_UIOnBefore, IP_OnlyDefeat
{
	public bool IsEnd;

	public override void Init()
	{
		base.Init();
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		((BChar as BattleEnemy).MyComponent as LastBoss_OnlyDefeat_Dialogue).OnlyDefeat_BattleStart.Activate();
	}

	public IEnumerator OnlyDefeat()
	{
		((BChar as BattleEnemy).MyComponent as LastBoss_OnlyDefeat_Dialogue).OnlyDefeat_LastTurn.Activate();
		yield return new WaitUntil(() => IsEnd);
	}
}
