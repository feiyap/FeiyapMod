namespace EItem;

public class RoseArmor : EquipBase
{
	public override void Init()
	{
		PlusPerStat.MaxHP = 20;
		PlusStat.atk = 1f;
		PlusStat.dod = -9f;
		base.Init();
	}
}
