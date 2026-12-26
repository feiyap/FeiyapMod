using System.Collections;
using UnityEngine;

public class B_Queen_3_T : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_F.GetStat.reg * 0.3f)).ToString());
	}

	public override void BuffStat()
	{
		if (View)
		{
			base.PlusDamageTick = (int)(base.Usestate_L.GetStat.reg * 0.2f);
		}
		else if (BattleSystem.instance != null && base.Usestate_F != null)
		{
			base.PlusHealTick = 0;
			base.PlusDamageTick = 0;
			if (BChar.HP <= 0 || View)
			{
				base.PlusHealTick = (int)(base.Usestate_F.GetStat.reg * 0.2f);
			}
			else
			{
				base.PlusDamageTick = (int)(base.Usestate_F.GetStat.reg * 0.2f);
			}
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.HP <= 0)
		{
			SelfDestroy();
		}
	}

	public IEnumerator Healing(int Healnum)
	{
		BChar.Heal(BattleSystem.instance.AllyTeam.DummyChar, Healnum, Cri: false, Force: true);
		yield return new WaitForSecondsRealtime(0.4f);
	}

	public override void DestroyByTurn()
	{
		base.DestroyByTurn();
		BattleSystem.DelayInput(Healing((int)(base.Usestate_F.GetStat.reg * 0.3f)));
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		if (base.StackNum == 0)
		{
			return;
		}
		int num = 0;
		foreach (StackBuff item in StackInfo)
		{
			num += (int)(item.UseState.GetStat.reg * 0.5f);
		}
		BChar.Heal(BattleSystem.instance.AllyTeam.DummyChar, num, Cri: false, Force: true);
	}
}
