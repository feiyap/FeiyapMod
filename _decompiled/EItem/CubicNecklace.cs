namespace EItem;

public class CubicNecklace : EquipBase
{
	public override void Init()
	{
		PlusPerStat.MaxHP = 15;
		PlusStat.dod = -5f;
		base.Init();
	}
}
