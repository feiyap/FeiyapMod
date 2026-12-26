namespace EItem;

public class RingofGambler : EquipBase
{
	public override void Init()
	{
		PlusStat.dod = 10f;
		PlusStat.cri = 15f;
		PlusStat.hit = -5f;
		base.Init();
	}
}
