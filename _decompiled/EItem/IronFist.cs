namespace EItem;

public class IronFist : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 15;
		PlusStat.def = 3f;
		PlusStat.hit = -6f;
		PlusStat.Penetration = 33f;
		base.Init();
	}
}
