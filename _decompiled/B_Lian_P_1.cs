using System.Collections;
using UnityEngine;

public class B_Lian_P_1 : Buff, IP_DamageTake
{
	private bool des;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!des && !NODEF)
		{
			BattleSystem.DelayInput(Destroy());
			des = true;
		}
	}

	public override void Init()
	{
		PlusStat.def = 25f;
		PlusStat.Strength = true;
	}

	public IEnumerator Destroy()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		SelfDestroy();
		yield return null;
	}
}
