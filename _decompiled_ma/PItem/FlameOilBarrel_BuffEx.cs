namespace PItem;

public class FlameOilBarrel_BuffEx : Buff_Ex
{
	public override void BuffStat()
	{
		base.BuffStat();
		base.PlusDamageTick = 4;
	}
}
