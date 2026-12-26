public class B_BarrierInk : Buff
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		BarrierHP += BChar.GetStat.maxhp;
	}
}
