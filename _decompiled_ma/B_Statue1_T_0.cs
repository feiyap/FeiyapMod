public class B_Statue1_T_0 : Buff
{
	public override void Init()
	{
		PlusPerStat.Damage = 15 * base.StackNum;
		base.Init();
	}
}
