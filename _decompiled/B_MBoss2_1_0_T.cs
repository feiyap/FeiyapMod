using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_MBoss2_1_0_T : Buff
{
	public override void Init()
	{
		base.Init();
		if (base.StackNum >= 4)
		{
			BattleSystem.DelayInput(Dead());
		}
	}

	public IEnumerator Dead()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		BChar.Dead();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_MBoss2_1_0_T, base.Usestate_L);
		}
	}
}
