using System.Collections;
using UnityEngine;

public class B_Control_4 : Buff, IP_DamageTake
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)((float)base.Usestate_F.GetStat.maxhp * 0.35f)).ToString());
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && !resist)
		{
			if (BChar.HP <= 0)
			{
				resist = true;
			}
			BattleSystem.instance.StartCoroutine(Heal(BChar));
			SelfDestroy();
		}
	}

	public IEnumerator Heal(BattleChar Char)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		BChar.Heal(base.Usestate_F, (int)((float)base.Usestate_F.GetStat.maxhp * 0.35f), Cri: false);
	}
}
