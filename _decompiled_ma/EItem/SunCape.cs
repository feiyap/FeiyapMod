namespace EItem;

public class SunCape : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 20;
		PlusStat.HIT_CC = 15f;
		PlusStat.RES_DOT = -20f;
		PlusStat.dod = -8f;
	}
}
