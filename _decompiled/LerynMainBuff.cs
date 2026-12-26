public class LerynMainBuff : Buff, IP_BattleEnd, IP_TurnEnd, IP_PlayerTurn
{
	public int Barrier;

	private int NowRemainTime
	{
		get
		{
			int num = 0;
			foreach (StackBuff item in StackInfo)
			{
				num += item.RemainTime;
			}
			return num;
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Strength = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Barrier > 0)
		{
			BarrierHP += Barrier;
			Barrier = 0;
		}
	}

	public void BattleEnd()
	{
		Heal();
	}

	public override void SelfdestroyPlus()
	{
		if (base.PlusHealTick == 0)
		{
			Heal();
		}
	}

	private void Heal()
	{
		if (BarrierHP > 0)
		{
			BChar.Heal(base.Usestate_L, BarrierHP, base.Usestate_L.GetCri());
		}
	}

	public void TurnEnd()
	{
		if (NowRemainTime == 1)
		{
			base.PlusHealTick = BarrierHP;
		}
	}

	public void Turn()
	{
		base.PlusHealTick = 0;
	}
}
