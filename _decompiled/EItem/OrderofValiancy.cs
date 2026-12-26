namespace EItem;

public class OrderofValiancy : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 15;
		PlusStat.RES_DEBUFF = 30f;
		base.Init();
	}
}
