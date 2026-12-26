namespace EItem;

public class LongSword : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 10;
		PlusStat.cri = 3f;
		PlusStat.hit = 2f;
		base.Init();
	}
}
