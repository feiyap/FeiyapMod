namespace EItem;

public class CrescentCape : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusPerStat.Heal = 15;
		PlusStat.dod = 5f;
		PlusPerStat.MaxHP = -20;
	}
}
