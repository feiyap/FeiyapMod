namespace EItem;

public class Ankh : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 15;
		PlusStat.HIT_DEBUFF = 28f;
		PlusStat.RES_CC = 10f;
		PlusStat.cri = -7f;
	}
}
