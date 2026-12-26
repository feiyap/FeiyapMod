public class B_Joey_12_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 20 * base.StackNum;
	}

	public override void FixedUpdate()
	{
		PlusPerStat.MaxHP = 20 * base.StackNum;
	}
}
