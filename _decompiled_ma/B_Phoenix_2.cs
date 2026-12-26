public class B_Phoenix_2 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 33 * base.StackNum;
		PlusStat.hit = -50 * base.StackNum;
		PlusStat.cri = -100f;
	}
}
