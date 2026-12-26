public class B_Outlaw_P_2 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10 * base.StackNum;
	}
}
