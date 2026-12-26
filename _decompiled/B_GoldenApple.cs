public class B_GoldenApple : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = 5f;
		PlusStat.hit = 5f;
		PlusStat.cri = 5f;
	}
}
