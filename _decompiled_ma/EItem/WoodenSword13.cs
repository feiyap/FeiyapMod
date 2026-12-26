namespace EItem;

public class WoodenSword13 : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 2f;
		PlusPerStat.Damage = 13;
		PlusStat.Penetration = 50f;
	}
}
