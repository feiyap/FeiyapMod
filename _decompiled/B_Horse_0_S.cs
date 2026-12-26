public class B_Horse_0_S : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10 * base.StackNum;
		PlusStat.hit = 3 * base.StackNum;
	}
}
