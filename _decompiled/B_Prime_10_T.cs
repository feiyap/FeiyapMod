public class B_Prime_10_T : Buff, IP_DamageTakeChange
{
	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (!Preview && Dmg >= 1)
		{
			SelfStackDestroy();
			return 1;
		}
		return Dmg;
	}

	public override void Init()
	{
		base.Init();
	}
}
