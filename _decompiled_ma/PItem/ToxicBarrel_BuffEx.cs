namespace PItem;

public class ToxicBarrel_BuffEx : Buff_Ex
{
	public override void BuffStat()
	{
		base.BuffStat();
		base.PlusDamageTick = 2;
	}
}
