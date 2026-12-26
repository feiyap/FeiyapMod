namespace EItem;

public class LifeStoneRing : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 20;
		PlusStat.RES_DOT = 15f;
	}
}
