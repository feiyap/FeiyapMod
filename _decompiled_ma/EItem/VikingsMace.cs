namespace EItem;

public class VikingsMace : EquipBase
{
	public override void Init()
	{
		PlusStat.atk = 2f;
		PlusStat.HEALTaken = 33f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.DMGTaken = 20f;
		PlusStat.maxhp = 4;
	}
}
