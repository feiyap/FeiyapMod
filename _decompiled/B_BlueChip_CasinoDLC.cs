public class B_BlueChip_CasinoDLC : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 10f;
		PlusStat.RES_DOT = -10f;
	}
}
