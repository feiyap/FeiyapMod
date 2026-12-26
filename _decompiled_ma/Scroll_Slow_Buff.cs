public class Scroll_Slow_Buff : Buff, IP_TurnEnd
{
	public override void Init()
	{
		PlusStat.spd = -3;
		base.Init();
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
