using System.Collections;
using UnityEngine;

public class B_FanaticBoss_BonusEffect : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && !resist)
		{
			resist = true;
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		SelfDestroy();
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
