namespace EItem;

public class StarRing : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 2f;
		PlusStat.def = 2f;
		PlusStat.cri = 2f;
		PlusStat.dod = 2f;
		PlusStat.hit = 2f;
		PlusStat.maxhp = 2;
		PlusStat.reg = 2f;
	}
}
