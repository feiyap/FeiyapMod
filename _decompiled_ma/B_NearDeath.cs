public class B_NearDeath : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 0f;
	}
}
