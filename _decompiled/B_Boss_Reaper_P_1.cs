public class B_Boss_Reaper_P_1 : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("a&", (base.StackNum * 50).ToString());
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HIT_DOT = 20 * base.StackNum;
	}
}
