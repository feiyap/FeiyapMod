using UnityEngine;

public class B_Sunset_E : Buff, IP_DamageTake
{
	private int OverDamage;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (BChar.HP < Dmg)
		{
			OverDamage += Dmg - BChar.HP;
			if (OverDamage > 0)
			{
				BattleSystem.instance.AllyTeam.partybarrier.BarrierHP += Mathf.RoundToInt((float)OverDamage * 0.3f);
				OverDamage = 0;
			}
		}
	}
}
