using System.Collections;
using UnityEngine;

public class B_Guard_P : Buff, IP_BuffAdd
{
	private int Max;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		Max = 0;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (Max <= 0 && addedbuff.BuffData.Debuff && BuffTaker == BChar)
		{
			Max++;
			BattleSystem.DelayInput(Damage());
		}
	}

	public IEnumerator Damage()
	{
		yield return new WaitForSeconds(0.5f);
		BChar.Damage(BChar, 15, Cri: false, Pain: true);
	}
}
