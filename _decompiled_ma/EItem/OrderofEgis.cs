namespace EItem;

public class OrderofEgis : EquipBase
{
	public override void Init()
	{
		PlusStat.def = 15f;
		PlusStat.DeadImmune = 30;
		PlusStat.HIT_CC = 30f;
		base.Init();
	}
}
