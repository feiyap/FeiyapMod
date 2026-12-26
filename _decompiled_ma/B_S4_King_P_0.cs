public class B_S4_King_P_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10 * base.StackNum;
	}
}
