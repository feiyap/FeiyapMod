public class P_ProgramMaster_Shield : Buff, IP_DamageTakeChange, IP_TurnEnd
{
	private int getdamage;

	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (!Preview)
		{
			getdamage += Dmg;
			if (getdamage > 900)
			{
				getdamage = 900;
			}
		}
		return Dmg;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", getdamage.ToString());
	}

	public void TurnEnd()
	{
		getdamage = 0;
	}
}
