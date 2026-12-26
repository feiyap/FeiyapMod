namespace EItem;

public class OrderofSacrifice : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Heal = 15;
		PlusStat.dod = 5f;
		PlusStat.RES_CC = 30f;
		base.Init();
	}
}
