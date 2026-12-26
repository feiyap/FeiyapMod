public class B_S4_Guard_0_0_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -10 * base.StackNum;
		PlusPerStat.Heal = -10 * base.StackNum;
		PlusStat.def = -10 * base.StackNum;
	}

	public override void FixedUpdate()
	{
		PlusPerStat.Damage = -10 * base.StackNum;
		PlusPerStat.Heal = -10 * base.StackNum;
		PlusStat.def = -10 * base.StackNum;
	}
}
