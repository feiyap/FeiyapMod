namespace EItem;

public class LuckPrayAmulet : EquipBase
{
	public override void Init()
	{
		PlusStat.HIT_CC = 25f;
		PlusStat.HIT_DEBUFF = 25f;
		PlusStat.HIT_DOT = 25f;
		base.Init();
	}
}
