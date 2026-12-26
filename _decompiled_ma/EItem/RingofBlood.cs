namespace EItem;

public class RingofBlood : EquipBase
{
	public override void Init()
	{
		PlusStat.hit = -10f;
		PlusStat.cri = 15f;
		PlusPerStat.Damage = 15;
		base.Init();
	}
}
