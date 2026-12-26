namespace EItem;

public class AmuletofAnger : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = 8f;
		PlusPerStat.MaxHP = 15;
		PlusStat.AggroPer = 50;
	}
}
