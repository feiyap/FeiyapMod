namespace Curse;

public class Curse_fatal : EquipCurse
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 50f;
	}
}
