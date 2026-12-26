namespace EItem;

public class WingofFuriae : EquipBase
{
	public override void Init()
	{
		PlusStat.dod = 12f;
		PlusStat.RES_DEBUFF = 20f;
		PlusPerStat.MaxHP = -25;
		base.Init();
	}
}
