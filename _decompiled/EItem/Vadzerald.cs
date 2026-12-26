namespace EItem;

public class Vadzerald : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10;
		PlusPerStat.Heal = 10;
		PlusStat.spd = 1;
		PlusStat.HIT_DOT = 20f;
		PlusStat.HIT_DEBUFF = 20f;
	}
}
