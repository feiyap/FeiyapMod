public class B_HerbBuff : Buff
{
	public override void Init()
	{
		PlusStat.dod = base.StackNum * 3;
		if (PlusStat.dod >= 5f)
		{
			PlusStat.dod = 5f;
		}
		base.Init();
	}
}
