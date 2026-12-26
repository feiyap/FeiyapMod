namespace EItem;

public class WoodenBat : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 20;
		PlusStat.hit = -8f;
		base.Init();
	}
}
