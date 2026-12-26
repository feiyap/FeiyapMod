namespace EItem;

public class Finale : EquipBase
{
	public override void Init()
	{
		PlusStat.hit = 2f;
		PlusPerStat.Damage = 15;
		PlusPerStat.MaxHP = -15;
		base.Init();
	}
}
