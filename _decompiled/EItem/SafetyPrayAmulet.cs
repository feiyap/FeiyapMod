namespace EItem;

public class SafetyPrayAmulet : EquipBase
{
	public override void Init()
	{
		PlusStat.RES_CC = 30f;
		PlusStat.RES_DEBUFF = 30f;
		PlusStat.RES_DOT = 30f;
		PlusStat.def = 10f;
		base.Init();
	}
}
