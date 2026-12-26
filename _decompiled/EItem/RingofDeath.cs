namespace EItem;

public class RingofDeath : EquipBase
{
	public override void Init()
	{
		PlusStat.PlusCriDmg = 15f;
		PlusStat.cri = 15f;
		PlusPerStat.MaxHP = -10;
		base.Init();
	}
}
