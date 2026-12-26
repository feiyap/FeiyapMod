public class B_MBoss2_1_1_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -5 * base.StackNum;
	}
}
