namespace EItem;

public class PrayersHand : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Heal = 20;
		PlusPerStat.Damage = -35;
		PlusStat.RES_DOT = 10f;
		base.Init();
	}
}
