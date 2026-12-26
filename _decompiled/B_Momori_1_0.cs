public class B_Momori_1_0 : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (10f + base.Usestate_L.GetStat.atk).ToString());
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.Strength = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.AllyTeam.partybarrier.GetBarrierHPOnly() >= 1)
		{
			PlusStat.def = 15f + base.Usestate_L.GetStat.atk;
		}
		else
		{
			PlusStat.def = 0f;
		}
	}
}
