public class B_SilverStein_6 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
		PlusStat.PerfectShield = true;
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		foreach (Buff buff in BChar.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: true))
		{
			buff.SelfDestroy();
		}
	}
}
