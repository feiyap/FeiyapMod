public class B_MBoss2_1_0_B : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15 * base.StackNum;
	}
}
