public class B_Trisha_6_S : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.cri = 8 * base.StackNum;
		PlusPerStat.Damage = 5 * base.StackNum;
		PlusStat.hit = 3 * base.StackNum;
	}

	public override void FixedUpdate()
	{
		PlusStat.cri = 8 * base.StackNum;
		PlusPerStat.Damage = 5 * base.StackNum;
		PlusStat.hit = 3 * base.StackNum;
		base.FixedUpdate();
	}
}
